// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.CenterSettings;
using ExamsBot.Models.Leads;
using ExamsBot.Models.Payments;
using ExamsBot.Models.TelegramUsers;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const string SummaryDateFormat = "yyyy-MM-dd";

        // Called by the scheduler in the evening. Tells every admin what happened in the center
        // today, at most once per day. Returns true when the summary was sent.
        public async ValueTask<bool> SendDailyAdminSummaryAsync(DateTime utcNow)
        {
            DateTime today = BotClock.TashkentDate(utcNow);
            string todayText = today.ToString(SummaryDateFormat, CultureInfo.InvariantCulture);

            string lastSentDate = await this.centerSettingProcessingService
                .RetrieveValueAsync(CenterSettingKeys.LastDailySummaryDate);

            if (lastSentDate == todayText)
            {
                return false;
            }

            // Remembered first: whatever happens next, admins are not written to twice for one day
            await this.centerSettingProcessingService
                .SaveValueAsync(CenterSettingKeys.LastDailySummaryDate, todayText);

            DateTime dayStartUtc = BotClock.ToUtc(today);

            int newUserCount = await this.telegramUserProcessingService.RetrieveAllTelegramUsers()
                .CountAsync(user => user.IsFullyRegistered && user.RegisteredAt >= dayStartUtc);

            int newLeadCount = await this.leadProcessingService.RetrieveAllLeads()
                .CountAsync(lead => lead.CreatedAt >= dayStartUtc);

            int waitingLeadCount = await this.leadProcessingService.RetrieveAllLeads()
                .CountAsync(lead => lead.Status == LeadStatus.New);

            int openAppealCount = await this.appealProcessingService.RetrieveAllAppeals()
                .CountAsync(appeal => appeal.Status == AppealStatus.Open);

            int submissionCount = await this.resultProcessingService.RetrieveAllResults()
                .CountAsync(result => result.SubmittedAt >= dayStartUtc);

            int absentCount = await this.attendanceProcessingService.RetrieveAllAttendances()
                .CountAsync(attendance => attendance.LessonDate == today && !attendance.IsPresent);

            // Summed in memory: SQLite cannot add up decimal columns
            List<Payment> payments = await this.paymentProcessingService.RetrieveAllPayments()
                .Where(payment => payment.CreatedAt >= dayStartUtc)
                .ToListAsync();

            bool hasNews = newUserCount > 0
                || newLeadCount > 0
                || waitingLeadCount > 0
                || openAppealCount > 0
                || submissionCount > 0
                || absentCount > 0
                || payments.Count > 0;

            // A day when nothing happened and nothing waits is not worth a message
            if (!hasNews)
            {
                return false;
            }

            string summary = BotTexts.DailySummary(
                day: today,
                newUserCount: newUserCount,
                newLeadCount: newLeadCount,
                waitingLeadCount: waitingLeadCount,
                openAppealCount: openAppealCount,
                submissionCount: submissionCount,
                absentCount: absentCount,
                paymentCount: payments.Count,
                paymentTotal: payments.Sum(payment => payment.Amount));

            foreach (TelegramUser admin in await this.telegramUserProcessingService.RetrieveAdminsAsync())
            {
                await TryNotifyAsync(admin, summary);
            }

            return true;
        }

        // The center's own contact text when the administration has set one
        private async ValueTask ShowContactAsync(TelegramUser user)
        {
            string contactInfo = await this.centerSettingProcessingService
                .RetrieveValueAsync(CenterSettingKeys.ContactInfo);

            await SendMenuAsync(
                user,
                contactInfo is null ? BotTexts.Contact : BotTexts.ContactWith(contactInfo));
        }

        // Adds "how to pay" under a text about a debt, when the administration has set it
        private async ValueTask<string> WithPaymentDetailsAsync(string text)
        {
            string paymentDetails = await this.centerSettingProcessingService
                .RetrieveValueAsync(CenterSettingKeys.PaymentDetails);

            return paymentDetails is null
                ? text
                : text + BotTexts.PaymentDetails(paymentDetails);
        }
    }
}
