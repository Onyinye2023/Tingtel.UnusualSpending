namespace Tingtel.UnusualSpending.Application.Interfaces
{
	public interface INotificationIdempotencyService
	{
		Task<bool> IsNotificationSentAsync(string notificationKey);
		Task MarkNotificationAsSentAsync(string notificationKey);
	}
}