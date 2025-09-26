using Tingtel.UnusualSpending.Application.Interfaces;
using Tingtel.UnusualSpending.Domain.Enums;
using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Application.Services
{
	public class SpendingCalculatorService : ISpendingCalculator
	{
		public List<SpendingComparisonResult> CompareSpending(List<Payment> currentMonthPayments, List<Payment> previousMonthPayments)
		{
			var results = new List<SpendingComparisonResult>();
			var categories = Enum.GetValues<Category>();

			foreach (var category in categories)
			{
				var currentMonthSpending = currentMonthPayments
					.Where(p => p.Category == category)
					.Sum(p => p.Price);

				var previousMonthSpending = previousMonthPayments
					.Where(p => p.Category == category)
					.Sum(p => p.Price);

				decimal increasePercentage = 0;
				if (previousMonthSpending > 0)
				{
					increasePercentage = ((currentMonthSpending - previousMonthSpending) / previousMonthSpending) * 100;
				}
				else if (currentMonthSpending > 0)
				{
					increasePercentage = 100;
				}

				results.Add(new SpendingComparisonResult
				{
					Category = category,
					CurrentMonthSpending = currentMonthSpending,
					PreviousMonthSpending = previousMonthSpending,
					IncreasePercentage = increasePercentage
				});
			}

			return results.Where(r => r.IsUnusual).ToList();
		}
	}
}