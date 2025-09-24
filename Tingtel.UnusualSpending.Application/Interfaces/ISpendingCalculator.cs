using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Application.Interfaces
{
	public interface ISpendingCalculator
	{
		List<SpendingComparisonResult> CompareSpending(List<Payment> currentMonthPayments, List<Payment> previousMonthPayments);
	}
}