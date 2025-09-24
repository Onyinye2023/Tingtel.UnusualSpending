using Tingtel.UnusualSpending.Domain.Enums;

namespace Tingtel.UnusualSpending.Domain.Models
{
	public class Payment
	{
		public decimal Price { get; set; }
		public string Description { get; set; } = string.Empty;
		public Category Category { get; set; }
		public DateTime Date { get; set; }
		public int UserId { get; set; }
	}
}