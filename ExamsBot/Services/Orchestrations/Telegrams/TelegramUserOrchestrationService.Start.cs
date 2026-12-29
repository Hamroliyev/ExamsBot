// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const string HelpCommand = "/help";
        private const string MenuCommand = "/menu";
        private const string CancelCommand = "/cancel";

        // Invitation links are "https://t.me/<bot>?start=<prefix><code>". Opening one sends
        // "/start <prefix><code>" to the bot, so nobody has to type a code.
        private const string GroupLinkPrefix = "g_";
        private const string ExamLinkPrefix = "t_";
        private const string ParentLinkPrefix = "p_";

        private async ValueTask<string> BuildGroupLinkAsync(string joinCode) =>
            await BuildLinkAsync(GroupLinkPrefix, joinCode);

        private async ValueTask<string> BuildExamLinkAsync(string testKey) =>
            await BuildLinkAsync(ExamLinkPrefix, testKey);

        private async ValueTask<string> BuildParentLinkAsync(string parentLinkCode) =>
            await BuildLinkAsync(ParentLinkPrefix, parentLinkCode);

        private async ValueTask<string> BuildLinkAsync(string prefix, string code)
        {
            string botUsername = await this.telegramService.RetrieveBotUsernameAsync();

            return $"https://t.me/{botUsername}?start={prefix}{code}";
        }

        // True for "/start" and "/start <payload>"; payload is null when there is none.
        private static bool TryGetStartPayload(string text, out string payload)
        {
            payload = null;

            if (text == StartCommand)
            {
                return true;
            }

            if (text is null || !text.StartsWith(StartCommand + " "))
            {
                return false;
            }

            string rest = text.Substring(StartCommand.Length).Trim();
            payload = rest.Length == 0 ? null : rest;

            return true;
        }

        // Who an invitation link is for; null when the payload is not one of ours.
        private static TelegramUserRole? RoleOfStartPayload(string payload)
        {
            if (payload is null)
            {
                return null;
            }

            if (payload.StartsWith(GroupLinkPrefix) || payload.StartsWith(ExamLinkPrefix))
            {
                return TelegramUserRole.Student;
            }

            return payload.StartsWith(ParentLinkPrefix) ? TelegramUserRole.Parent : null;
        }

        // "/start" from a registered user: the menu, or what the invitation link was for.
        private async ValueTask HandleStartAsync(TelegramUser user, string payload)
        {
            await ResetConversationAsync(user);

            if (RoleOfStartPayload(payload) is null)
            {
                await SendMenuAsync(user, BotTexts.MenuTitle);

                return;
            }

            await ApplyStartPayloadAsync(user, payload);
        }

        private async ValueTask ApplyStartPayloadAsync(TelegramUser user, string payload)
        {
            TelegramUserRole? linkRole = RoleOfStartPayload(payload);

            if (linkRole is null)
            {
                return;
            }

            // A group link opened by a parent or a teacher cannot do anything for them
            if (user.Role != linkRole)
            {
                await SendMenuAsync(user, BotTexts.LinkIsForOtherRole(linkRole.Value));

                return;
            }

            string code = payload.Substring(GroupLinkPrefix.Length);

            // The matching conversation is opened first, so that a wrong or outdated
            // code can simply be typed again
            if (payload.StartsWith(GroupLinkPrefix))
            {
                await SetConversationAsync(user, ConversationState.JoiningGroupCode);
                await JoinGroupByCodeAsync(user, code);
            }
            else if (payload.StartsWith(ExamLinkPrefix))
            {
                await SetConversationAsync(user, ConversationState.SubmittingExamCode);
                await ReceiveExamCodeAsync(user, code);
            }
            else
            {
                await SetConversationAsync(user, ConversationState.LinkingChildCode);
                await LinkChildByCodeAsync(user, code);
            }
        }

        // The second page of the menu: things people need rarely
        private async ValueTask ShowMoreMenuAsync(TelegramUser user)
        {
            await ResetConversationAsync(user);
            await SendAsync(user, BotTexts.MoreMenuTitle, MoreKeyboard(user.Role));
        }

        private async ValueTask ShowHelpAsync(TelegramUser user)
        {
            await ResetConversationAsync(user);
            await SendMenuAsync(user, BotTexts.Help(user.Role));
        }
    }
}
