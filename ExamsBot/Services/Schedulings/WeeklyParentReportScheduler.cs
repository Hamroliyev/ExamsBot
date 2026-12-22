// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Services.Orchestrations.Telegrams;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ExamsBot.Services.Schedulings
{
    /// <summary>
    /// Sends parents their weekly report on Sunday evening, Tashkent time.
    /// The orchestration service skips parents who already got one this week,
    /// so checking repeatedly inside the window is safe.
    /// </summary>
    public class WeeklyParentReportScheduler : BackgroundService
    {
        private static readonly TimeSpan TashkentOffset = TimeSpan.FromHours(5);
        private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(15);
        private const DayOfWeek ReportDay = DayOfWeek.Sunday;
        private const int WindowStartHour = 18;
        private const int WindowEndHour = 22;

        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public WeeklyParentReportScheduler(
            IServiceScopeFactory serviceScopeFactory,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.serviceScopeFactory = serviceScopeFactory;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public static bool IsReportWindow(DateTimeOffset now)
        {
            DateTimeOffset tashkentTime = now.ToOffset(TashkentOffset);

            return tashkentTime.DayOfWeek == ReportDay
                && tashkentTime.Hour >= WindowStartHour
                && tashkentTime.Hour < WindowEndHour;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    DateTimeOffset now = this.dateTimeBroker.GetCurrentDateTime();

                    if (IsReportWindow(now))
                    {
                        await using AsyncServiceScope scope =
                            this.serviceScopeFactory.CreateAsyncScope();

                        int sentCount = await scope.ServiceProvider
                            .GetRequiredService<ITelegramUserOrchestrationService>()
                            .SendWeeklyParentReportsAsync(now.UtcDateTime);

                        if (sentCount > 0)
                        {
                            this.loggingBroker.LogInformation(
                                $"Weekly parent reports sent: {sentCount}");
                        }
                    }
                }
                catch (Exception exception)
                {
                    // A failed run must not stop the scheduler; the next check retries
                    this.loggingBroker.LogError(exception);
                }

                await Task.Delay(CheckInterval, stoppingToken);
            }
        }
    }
}
