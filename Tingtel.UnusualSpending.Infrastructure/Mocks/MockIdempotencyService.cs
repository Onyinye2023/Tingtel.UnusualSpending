using Tingtel.UnusualSpending.Application.Interfaces;

namespace Tingtel.UnusualSpending.Infrastructure.Mocks
{
	public class MockIdempotencyService : INotificationIdempotencyService
	{
		private readonly HashSet<string> _processedNotifications = new();

		public Task<bool> IsNotificationSentAsync(string notificationKey)
		{
			return Task.FromResult(_processedNotifications.Contains(notificationKey));
		}

		public Task MarkNotificationAsSentAsync(string notificationKey)
		{
			_processedNotifications.Add(notificationKey);
			return Task.CompletedTask;
		}

		public void Clear()
		{
			_processedNotifications.Clear();
		}
	}
}