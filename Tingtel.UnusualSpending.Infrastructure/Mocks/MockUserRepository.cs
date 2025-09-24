using Tingtel.UnusualSpending.Application.Interfaces;
using Tingtel.UnusualSpending.Domain.Enums;
using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Infrastructure.Mocks
{
	public class MockUserRepository : IUserRepository
	{
		public async Task<List<User>> GetAllUsersAsync()
		{
			await Task.Delay(10);

			return new List<User>
			{
				new User
				{
					Id = 1,
					Name = "John Doe",
					Email = "john.doe@example.com",
					PhoneNumber = "+1234567890",
					PreferredChannels = new List<NotificationChannel> { NotificationChannel.Email, NotificationChannel.SMS }
				},
				new User
				{
					Id = 2,
					Name = "Jane Smith",
					Email = "jane.smith@example.com",
					PreferredChannels = new List<NotificationChannel> { NotificationChannel.PushNotification }
				}
			};
		}
	}
}