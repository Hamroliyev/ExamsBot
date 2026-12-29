// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUserMessages;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public interface ITelegramUserOrchestrationService
    {
        ValueTask<TelegramUserMessage> ProcessTelegramUserAsync(
            TelegramUserMessage telegramUserMessage);

        // Sends the weekly report to every parent who has not had one in the last six days.
        // Returns how many parents received it.
        ValueTask<int> SendWeeklyParentReportsAsync(DateTime utcNow);

        // Closes the exams whose deadline has passed. Returns how many were closed.
        ValueTask<int> CloseExpiredExamsAsync(DateTime utcNow);

        // Tells the admins what happened today, at most once a day. Returns true when it was sent.
        ValueTask<bool> SendDailyAdminSummaryAsync(DateTime utcNow);
    }
}
