using Microsoft.Extensions.Logging;
using Tingtel.UnusualSpending.Application.Interfaces;
using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Application.Services
{
	public class NotifyUsersOfUnusualSpendingMonthly
	{
		private readonly IUserRepository _userRepository;
		private readonly IPaymentRepository _paymentRepository;
		private readonly INotificationSender _notificationSender;
		private readonly ISpendingCalculator _spendingCalculator;
		private readonly INotificationIdempotencyService _idempotencyService;
		private readonly NotificationComposer _notificationComposer;
		private readonly ILogger<NotifyUsersOfUnusualSpendingMonthly> _logger;

		public NotifyUsersOfUnusualSpendingMonthly(
			IUserRepository userRepository,
			IPaymentRepository paymentRepository,
			INotificationSender notificationSender,
			ISpendingCalculator spendingCalculator,
			INotificationIdempotencyService idempotencyService,
			ILogger<NotifyUsersOfUnusualSpendingMonthly> logger)
		{
			_userRepository = userRepository;
			_paymentRepository = paymentRepository;
			_notificationSender = notificationSender;
			_spendingCalculator = spendingCalculator;
			_idempotencyService = idempotencyService;
			_logger = logger;
			_notificationComposer = new NotificationComposer();
		}

		public async Task ExecuteAsync(DateTime processingDate)
		{
			_logger.LogInformation("Starting unusual spending detection for {ProcessingDate:yyyy-MM}", processingDate);

			try
			{
				var users = await _userRepository.GetAllUsersAsync();
				_logger.LogInformation("Retrieved {UserCount} users", users.Count);

				var currentMonthStart = new DateTime(processingDate.Year, processingDate.Month, 1);
				var previousMonthStart = currentMonthStart.AddMonths(-1);

				foreach (var user in users)
				{
					await ProcessUserUnusualSpending(user, currentMonthStart, previousMonthStart, processingDate);
				}

				_logger.LogInformation("Completed unusual spending detection for {ProcessingDate:yyyy-MM}", processingDate);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error during unusual spending detection for {ProcessingDate:yyyy-MM}", processingDate);
				throw;
			}
		}

		private async Task ProcessUserUnusualSpending(User user, DateTime currentMonthStart, DateTime previousMonthStart, DateTime processingDate)
		{
			try
			{
				var notificationKey = $"{user.Id}_{currentMonthStart:yyyyMM}";

				if (await _idempotencyService.IsNotificationSentAsync(notificationKey))
				{
					_logger.LogInformation("User {UserId} already processed for {Month:yyyy-MM}, skipping", user.Id, currentMonthStart);
					return;
				}

				var currentMonthPayments = await _paymentRepository.GetPaymentsByUserAndPeriodAsync(
					user.Id, currentMonthStart, currentMonthStart.AddMonths(1).AddDays(-1));

				var previousMonthPayments = await _paymentRepository.GetPaymentsByUserAndPeriodAsync(
					user.Id, previousMonthStart, previousMonthStart.AddMonths(1).AddDays(-1));

				_logger.LogDebug("User {UserId}: {CurrentCount} current month payments, {PreviousCount} previous month payments",
					user.Id, currentMonthPayments.Count, previousMonthPayments.Count);

				var unusualSpending = _spendingCalculator.CompareSpending(currentMonthPayments, previousMonthPayments);

				if (!unusualSpending.Any())
				{
					_logger.LogDebug("No unusual spending detected for user {UserId}", user.Id);
					await _idempotencyService.MarkNotificationAsSentAsync(notificationKey);
					return;
				}

				_logger.LogInformation("User {UserId} has unusual spending in {CategoryCount} categories",
					user.Id, unusualSpending.Count);

				var notification = _notificationComposer.ComposeUnusualSpendingNotification(user, unusualSpending);
				notification.NotificationId = notificationKey;

				var sentSuccessfully = await _notificationSender.SendNotificationAsync(notification);

				if (sentSuccessfully)
				{
					await _idempotencyService.MarkNotificationAsSentAsync(notificationKey);
					_logger.LogInformation("Notification sent successfully to user {UserId}", user.Id);
				}
				else
				{
					_logger.LogWarning("Failed to send notification to user {UserId}", user.Id);
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error processing unusual spending for user {UserId}", user.Id);
			}
		}
	}
}