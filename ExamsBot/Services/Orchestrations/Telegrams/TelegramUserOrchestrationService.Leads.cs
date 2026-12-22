// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Models.Leads;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const int MaxLeadInterestLength = 500;

        // Student or parent: ask to be enrolled in a course. The request becomes a lead
        // the administration follows up on; name and phone come from registration.
        private async ValueTask StartLeadAsync(TelegramUser user)
        {
            Lead openLead = await this.leadProcessingService
                .RetrieveOpenLeadByTelegramUserIdAsync(user.Id);

            // One request at a time: a second one would only duplicate the first
            if (openLead is not null)
            {
                await ResetConversationAsync(user);
                await SendMenuAsync(user, BotTexts.LeadAlreadyOpen);

                return;
            }

            await SetConversationAsync(user, ConversationState.WritingLeadInterest);
            await SendAsync(user, BotTexts.AskLeadInterest, CancelKeyboard());
        }

        private async ValueTask CreateLeadFromInterestAsync(TelegramUser user, string interest)
        {
            if (interest.Length > MaxLeadInterestLength)
            {
                await SendAsync(user, BotTexts.LeadInterestTooLong);

                return;
            }

            Lead lead = await this.leadProcessingService.CreateLeadAsync(
                fullName: user.FullName,
                phoneNumber: user.PhoneNumber,
                interest: SingleLine(interest),
                source: LeadSource.Bot,
                telegramUserId: user.Id);

            await ResetConversationAsync(user);
            await SendMenuAsync(user, BotTexts.LeadCreated);

            List<TelegramUser> admins = await this.telegramUserProcessingService.RetrieveAdminsAsync();

            string notification = BotTexts.NewLeadNotification(
                fullName: lead.FullName,
                role: user.Role,
                phoneNumber: lead.PhoneNumber,
                interest: lead.Interest);

            foreach (TelegramUser admin in admins)
            {
                await TryNotifyAsync(admin, notification);
            }
        }
    }
}
