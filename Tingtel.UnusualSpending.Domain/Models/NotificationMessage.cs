namespace Tingtel.UnusualSpending.Domain.Models
{
	public class NotificationMessage
	{
		public string Subject { get; set; } = string.Empty;
		public string Body { get; set; } = string.Empty;
		public List<NotificationChannel> Channels { get; set; } = new();
		public int UserId { get; set; }
		public string NotificationId { get; set; } = Guid.NewGuid().ToString();
	}
}