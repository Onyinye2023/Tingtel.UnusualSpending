using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Application.Services
{
	public class NotificationComposer
	{
		public NotificationMessage ComposeUnusualSpendingNotification(User user, List<SpendingComparisonResult> unusualSpending)
		{
			var totalUnusualSpending = unusualSpending.Sum(r => r.CurrentMonthSpending);

			var subject = $"Unusual spending of ${totalUnusualSpending:0} detected!";

			var body = $@"Hello {user.Name}!

				We have detected unusually high spending on your account in these categories:";

			foreach (var spending in unusualSpending)
			{
				body += $"\nYou spent ${spending.CurrentMonthSpending:0} on {spending.Category}";
			}

			body += "\n\nLove,\nTingtel";

			return new NotificationMessage
			{
				Subject = subject,
				Body = body,
				Channels = user.PreferredChannels,
				UserId = user.Id
			};
		}
	}
}