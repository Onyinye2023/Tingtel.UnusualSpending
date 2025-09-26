using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Tingtel.UnusualSpending.Application.Interfaces;
using Tingtel.UnusualSpending.Application.Services;
using Tingtel.UnusualSpending.Infrastructure.Mocks;

namespace Tingtel.UnusualSpending.Console
{
	class Program
	{
		static async Task Main(string[] args)
		{
			var host = CreateHostBuilder(args).Build();

			var service = host.Services.GetRequiredService<NotifyUsersOfUnusualSpendingMonthly>();

			await service.ExecuteAsync(DateTime.Now);

			System.Console.WriteLine("Unusual spending detection completed!");
		}

		static IHostBuilder CreateHostBuilder(string[] args) =>
			Host.CreateDefaultBuilder(args)
				.ConfigureServices((context, services) =>
				{
					services.AddScoped<IUserRepository, MockUserRepository>();
					services.AddScoped<IPaymentRepository, MockPaymentRepository>();
					services.AddScoped<INotificationSender, MockNotificationSender>();
					services.AddScoped<ISpendingCalculator, SpendingCalculatorService>();
					services.AddScoped<INotificationIdempotencyService, MockIdempotencyService>();
					services.AddScoped<NotifyUsersOfUnusualSpendingMonthly>();

					services.AddLogging(builder =>
					{
						builder.AddConsole();
						builder.SetMinimumLevel(LogLevel.Information);
					});
				});
	}
}