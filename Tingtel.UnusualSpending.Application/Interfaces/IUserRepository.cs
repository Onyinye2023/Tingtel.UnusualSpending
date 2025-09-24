using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Application.Interfaces
{
	public interface IUserRepository
	{
		Task<List<User>> GetAllUsersAsync();
	}
}