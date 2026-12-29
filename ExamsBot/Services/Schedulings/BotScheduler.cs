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
    /// Does the things the bot must do on its own, without anyone writing to it:
    /// closes exams whose deadline has passed, tells the admins every evening what happened
    /// today, and sends parents their weekly report on Sunday evening, Tashkent time.
    /// Every task is safe to repeat: an exam is closed once, and the orchestration service
    /// skips parents who already got this week's report.
    /// </summary>
    public class BotScheduler : BackgroundService
    {
        private static readonly TimeSpan TashkentOffset = TimeSpan.FromHours(5);
        private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(1);
        private const DayOfWeek ReportDay = DayOfWeek.Sunday;
        private const int WindowStartHour = 18;
        private const int WindowEndHour = 22;
        private const int SummaryStartHour = 20;
        private const int SummaryEndHour = 23;

        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public BotScheduler(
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

        // The admins' daily summary goes out in the evening, when the day's work is done
        public static bool IsDailySummaryWindow(DateTimeOffset now)
        {
            int hour = now.ToOffset(TashkentOffset).Hour;

            return hour >= SummaryStartHour && hour < SummaryEndHour;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await RunTasksAsync(this.dateTimeBroker.GetCurrentDateTime());
                }
                catch (Exception exception)
                {
                    // A failed run must not stop the scheduler; the next check retries
                    this.loggingBroker.LogError(exception);
                }

                await Task.Delay(CheckInterval, stoppingToken);
            }
        }

        private async Task RunTasksAsync(DateTimeOffset now)
        {
            await using AsyncServiceScope scope = this.serviceScopeFactory.CreateAsyncScope();

            ITelegramUserOrchestrationService telegramUserOrchestrationService =
                scope.ServiceProvider.GetRequiredService<ITelegramUserOrchestrationService>();

            int closedCount = await telegramUserOrchestrationService
                .CloseExpiredExamsAsync(now.UtcDateTime);

            if (closedCount > 0)
            {
                this.loggingBroker.LogInformation($"Exams closed by deadline: {closedCount}");
            }

            if (IsDailySummaryWindow(now))
            {
                await telegramUserOrchestrationService.SendDailyAdminSummaryAsync(now.UtcDateTime);
            }

            if (!IsReportWindow(now))
            {
                return;
            }

            int sentCount = await telegramUserOrchestrationService
                .SendWeeklyParentReportsAsync(now.UtcDateTime);

            if (sentCount > 0)
            {
                this.loggingBroker.LogInformation($"Weekly parent reports sent: {sentCount}");
            }
        }
    }
}
