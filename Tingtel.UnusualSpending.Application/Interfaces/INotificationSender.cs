using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Application.Interfaces
{
	public interface INotificationSender
	{
		Task<bool> SendNotificationAsync(NotificationMessage notification);
	}
}