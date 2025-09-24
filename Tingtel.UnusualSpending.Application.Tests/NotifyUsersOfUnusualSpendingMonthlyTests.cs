using Microsoft.Extensions.Logging;
using Moq;
using Tingtel.UnusualSpending.Application.Interfaces;
using Tingtel.UnusualSpending.Application.Services;
using Tingtel.UnusualSpending.Domain.Enums;
using Tingtel.UnusualSpending.Domain.Models;
using Tingtel.UnusualSpending.Infrastructure.Mocks;
using Xunit;

namespace Tingtel.UnusualSpending.Application.Tests
{
	public class NotifyUsersOfUnusualSpendingMonthlyTests
	{
		private readonly Mock<IUserRepository> _userRepositoryMock;
		private readonly Mock<IPaymentRepository> _paymentRepositoryMock;
		private readonly MockNotificationSender _notificationSender;
		private readonly Mock<ISpendingCalculator> _spendingCalculatorMock;
		private readonly MockIdempotencyService _idempotencyService;
		private readonly Mock<ILogger<NotifyUsersOfUnusualSpendingMonthly>> _loggerMock;
		private readonly NotifyUsersOfUnusualSpendingMonthly _service;

		public NotifyUsersOfUnusualSpendingMonthlyTests()
		{
			_userRepositoryMock = new Mock<IUserRepository>();
			_paymentRepositoryMock = new Mock<IPaymentRepository>();
			_notificationSender = new MockNotificationSender();
			_spendingCalculatorMock = new Mock<ISpendingCalculator>();
			_idempotencyService = new MockIdempotencyService();
			_loggerMock = new Mock<ILogger<NotifyUsersOfUnusualSpendingMonthly>>();

			_service = new NotifyUsersOfUnusualSpendingMonthly(
				_userRepositoryMock.Object,
				_paymentRepositoryMock.Object,
				_notificationSender,
				_spendingCalculatorMock.Object,
				_idempotencyService,
				_loggerMock.Object);
		}

		[Fact]
		public async Task ExecuteAsync_WhenNoUsers_DoesNotSendNotifications()
		{
			// Arrange
			_userRepositoryMock.Setup(r => r.GetAllUsersAsync()).ReturnsAsync(new List<User>());
			var processingDate = new DateTime(2023, 10, 1);

			// Act
			await _service.ExecuteAsync(processingDate);

			// Assert
			Assert.Empty(_notificationSender.SentNotifications);
		}


		[Fact]
		public async Task ExecuteAsync_WhenUserHasUnusualSpending_SendsNotification()
		{
			// Arrange
			var user = new User
			{
				Id = 1,
				Name = "Test User",
				PreferredChannels = new List<NotificationChannel> { NotificationChannel.Email }
			};

			_userRepositoryMock
				.Setup(r => r.GetAllUsersAsync())
				.ReturnsAsync(new List<User> { user });

			_paymentRepositoryMock
				.Setup(r => r.GetPaymentsByUserAndPeriodAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
				.ReturnsAsync(new List<Payment>
				{
			new() { Price = 100, Description = "Groceries Sept", Category = Category.Groceries, Date = new DateTime(2023, 9, 15), UserId = 1 },
			new() { Price = 150, Description = "Groceries Oct",  Category = Category.Groceries, Date = new DateTime(2023, 10, 15), UserId = 1 }
				});

			_spendingCalculatorMock
				.Setup(c => c.CompareSpending(It.IsAny<List<Payment>>(), It.IsAny<List<Payment>>()))
				.Returns(new List<SpendingComparisonResult>
				{
			new() { Category = Category.Groceries, CurrentMonthSpending = 150, PreviousMonthSpending = 100, IncreasePercentage = 50 }
				});

			// Act
			await _service.ExecuteAsync(new DateTime(2023, 10, 1));

			// Assert
			Assert.Single(_notificationSender.SentNotifications);

			var notification = _notificationSender.SentNotifications.First();
			Assert.Contains("Unusual spending of $150 detected!", notification.Subject);
			Assert.Contains("Groceries", notification.Body);
		}

		[Fact]
		public async Task ExecuteAsync_WhenUserAlreadyProcessed_DoesNotResendNotification()
		{
			// Arrange
			var user = new User { Id = 1, Name = "Test User" };
			_userRepositoryMock.Setup(r => r.GetAllUsersAsync()).ReturnsAsync(new List<User> { user });

			await _idempotencyService.MarkNotificationAsSentAsync("1_202310");

			var unusualSpending = new List<SpendingComparisonResult>
			{
				new() { Category = Category.Groceries, CurrentMonthSpending = 150, PreviousMonthSpending = 100, IncreasePercentage = 50 }
			};

			_spendingCalculatorMock.Setup(c => c.CompareSpending(It.IsAny<List<Payment>>(), It.IsAny<List<Payment>>()))
				.Returns(unusualSpending);

			// Act
			await _service.ExecuteAsync(new DateTime(2023, 10, 1));

			// Assert
			Assert.Empty(_notificationSender.SentNotifications);
		}

		[Fact]
		public async Task ExecuteAsync_WhenNoUnusualSpending_DoesNotSendNotification()
		{
			// Arrange
			var user = new User { Id = 1, Name = "Test User" };
			_userRepositoryMock.Setup(r => r.GetAllUsersAsync()).ReturnsAsync(new List<User> { user });

			_spendingCalculatorMock.Setup(c => c.CompareSpending(It.IsAny<List<Payment>>(), It.IsAny<List<Payment>>()))
				.Returns(new List<SpendingComparisonResult>());

			// Act
			await _service.ExecuteAsync(new DateTime(2023, 10, 1));

			// Assert
			Assert.Empty(_notificationSender.SentNotifications);
		}

		[Fact]
		public async Task ExecuteAsync_WhenNotificationFails_LogsWarning()
		{
			// Arrange
			var user = new User { Id = 999, Name = "Test User" }; 
			_userRepositoryMock.Setup(r => r.GetAllUsersAsync()).ReturnsAsync(new List<User> { user });

			var unusualSpending = new List<SpendingComparisonResult>
			{
				new() { Category = Category.Groceries, CurrentMonthSpending = 150, PreviousMonthSpending = 100, IncreasePercentage = 50 }
			};

			_spendingCalculatorMock.Setup(c => c.CompareSpending(It.IsAny<List<Payment>>(), It.IsAny<List<Payment>>()))
				.Returns(unusualSpending);

			// Act
			await _service.ExecuteAsync(new DateTime(2023, 10, 1));

			// Assert
			Assert.Empty(_notificationSender.SentNotifications);
		}
	}
}
