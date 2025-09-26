using Tingtel.UnusualSpending.Application.Interfaces;
using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Infrastructure.Mocks
{
	public class MockNotificationSender : INotificationSender
	{
		private readonly List<NotificationMessage> _sentNotifications = new();
		public IReadOnlyList<NotificationMessage> SentNotifications => _sentNotifications.AsReadOnly();

		public Task<bool> SendNotificationAsync(NotificationMessage notification)
		{

			foreach (var channel in notification.Channels)
			{
				Console.WriteLine($"Sending to {channel} for user {notification.UserId}:");
				Console.WriteLine($"Subject: {notification.Subject}");
				Console.WriteLine($"Body: {notification.Body}");
				Console.WriteLine("---");
			}

			_sentNotifications.Add(notification);

			return Task.FromResult(true);
		}
	}
}