using Tingtel.UnusualSpending.Application.Interfaces;
using Tingtel.UnusualSpending.Domain.Enums;
using Tingtel.UnusualSpending.Domain.Models;

namespace Tingtel.UnusualSpending.Infrastructure.Mocks
{
	public class MockPaymentRepository : IPaymentRepository
	{
		private readonly Dictionary<int, List<Payment>> _userPayments = new();

		public MockPaymentRepository()
		{
			InitializeMockData();
		}

		private void InitializeMockData()
		{
			var currentMonth = DateTime.Now;
			var previousMonth = currentMonth.AddMonths(-1);

			_userPayments[1] = new List<Payment>
			{
				new Payment { UserId = 1, Price = 148, Category = Category.Groceries, Date = currentMonth.AddDays(-5) },
				new Payment { UserId = 1, Price = 1000, Category = Category.Travel, Date = currentMonth.AddDays(-10) },
				new Payment { UserId = 1, Price = 100, Category = Category.Entertainment, Date = currentMonth.AddDays(-15) },

				new Payment { UserId = 1, Price = 80, Category = Category.Groceries, Date = previousMonth.AddDays(-5) },
				new Payment { UserId = 1, Price = 400, Category = Category.Travel, Date = previousMonth.AddDays(-10) },
				new Payment { UserId = 1, Price = 90, Category = Category.Entertainment, Date = previousMonth.AddDays(-15) }
			};

			_userPayments[2] = new List<Payment>
			{
				new Payment { UserId = 2, Price = 200, Category = Category.Restaurants, Date = currentMonth.AddDays(-3) },
				new Payment { UserId = 2, Price = 180, Category = Category.Restaurants, Date = previousMonth.AddDays(-3) }
			};

			_userPayments[3] = new List<Payment>
			{
				new Payment { UserId = 3, Price = 300, Category = Category.Golf, Date = currentMonth.AddDays(-7) }
			};
		}

		public Task<List<Payment>> GetPaymentsByUserAndPeriodAsync(int userId, DateTime startDate, DateTime endDate)
		{
			if (_userPayments.TryGetValue(userId, out var payments))
			{
				return Task.FromResult(payments.Where(p => p.Date >= startDate && p.Date <= endDate).ToList());
			}

			return Task.FromResult(new List<Payment>());
		}
	}
}