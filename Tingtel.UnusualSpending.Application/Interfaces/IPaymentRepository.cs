using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Application.Interfaces
{
	public interface IPaymentRepository
	{
		Task<List<Payment>> GetPaymentsByUserAndPeriodAsync(int userId, DateTime startDate, DateTime endDate);
	}
}