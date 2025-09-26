using Tingtel.UnusualSpending.Application.Services;
using Tingtel.UnusualSpending.Domain.Enums;
using Tingtel.UnusualSpending.Domain.Models;
using Xunit;

namespace Tingtel.UnusualSpending.Tests
{
	public class SpendingCalculatorTests
	{
		private readonly SpendingCalculatorService _calculator = new SpendingCalculatorService();

		[Fact]
		public void CompareSpending_WhenNoUnusualSpending_ReturnsEmptyList()
		{
			// Arrange
			var currentMonth = new List<Payment>
			{
				new Payment { Category = Category.Groceries, Price = 100 },
				new Payment { Category = Category.Restaurants, Price = 200 }
			};

			var previousMonth = new List<Payment>
			{
				new Payment { Category = Category.Groceries, Price = 90 },
				new Payment { Category = Category.Restaurants, Price = 180 }
			};

			// Act
			var result = _calculator.CompareSpending(currentMonth, previousMonth);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void CompareSpending_WhenUnusualSpendingDetected_ReturnsCategories()
		{
			// Arrange
			var currentMonth = new List<Payment>
			{
				new Payment { Category = Category.Groceries, Price = 150 }, 
                new Payment { Category = Category.Travel, Price = 300 }     
            };

			var previousMonth = new List<Payment>
			{
				new Payment { Category = Category.Groceries, Price = 100 },
				new Payment { Category = Category.Travel, Price = 100 }
			};

			// Act
			var result = _calculator.CompareSpending(currentMonth, previousMonth);

			// Assert
			Assert.Equal(2, result.Count);
			Assert.Contains(result, r => r.Category == Category.Groceries && r.IncreasePercentage == 50);
			Assert.Contains(result, r => r.Category == Category.Travel && r.IncreasePercentage == 200);
		}

		[Fact]
		public void CompareSpending_WhenZeroPreviousSpending_ConsidersAsUnusual()
		{
			// Arrange
			var currentMonth = new List<Payment>
			{
				new Payment { Category = Category.Golf, Price = 300 }
			};

			var previousMonth = new List<Payment>(); 

			// Act
			var result = _calculator.CompareSpending(currentMonth, previousMonth);

			// Assert
			Assert.Single(result);
			Assert.Equal(Category.Golf, result[0].Category);
			Assert.Equal(100, result[0].IncreasePercentage); 
		}

		[Fact]
		public void CompareSpending_WhenExact50PercentIncrease_ReturnsCategory()
		{
			// Arrange
			var currentMonth = new List<Payment>
			{
				new Payment { Category = Category.Entertainment, Price = 150 }
			};

			var previousMonth = new List<Payment>
			{
				new Payment { Category = Category.Entertainment, Price = 100 }
			};

			// Act
			var result = _calculator.CompareSpending(currentMonth, previousMonth);

			// Assert
			Assert.Single(result);
			Assert.Equal(50, result[0].IncreasePercentage);
		}
	}
}