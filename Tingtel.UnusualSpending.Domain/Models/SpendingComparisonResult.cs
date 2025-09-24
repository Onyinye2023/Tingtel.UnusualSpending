using Tingtel.UnusualSpending.Domain.Enums;

namespace Tingtel.UnusualSpending.Domain.Models
{
	public class SpendingComparisonResult
	{
		public Category Category { get; set; }
		public decimal CurrentMonthSpending { get; set; }
		public decimal PreviousMonthSpending { get; set; }
		public decimal IncreasePercentage { get; set; }
		public bool IsUnusual => IncreasePercentage >= 50;
	}
}