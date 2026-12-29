// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Models.TelegramUsers;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const int MaxNameLength = 100;

        // Registration: 1) share own phone number, 2) confirm or send full name,
        // 3) choose student or parent (teachers are appointed by an admin later).
        // Someone who came by an invitation link skips step 3: the link says who they are.
        private async ValueTask RegisterAsync(TelegramUserMessage telegramUserMessage)
        {
            TelegramUser user = telegramUserMessage.TelegramUser;
            string text = telegramUserMessage.MessageText?.Trim();

            await RememberStartPayloadAsync(user, telegramUserMessage.MessageType, text);

            if (string.IsNullOrWhiteSpace(user.PhoneNumber))
            {
                if (telegramUserMessage.MessageType == TelegramUserMessageType.Contact &&
                    !string.IsNullOrWhiteSpace(text))
                {
                    // TelegramService carries the shared phone number as the message text
                    user.PhoneNumber = text;
                    user.CurrentRegistrationStep = RegistrationStep.WaitingForFullName;
                    await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);
                    await AskNameAsync(user);
                }
                else
                {
                    await SendAsync(user, BotTexts.Welcome, SharePhoneKeyboard());
                }

                return;
            }

            if (user.CurrentRegistrationStep == RegistrationStep.WaitingForRole)
            {
                await ReceiveRoleAsync(user, text);

                return;
            }

            bool isTextMessage = telegramUserMessage.MessageType == TelegramUserMessageType.Text
                && !string.IsNullOrWhiteSpace(text);

            // The name Telegram already knows is kept when the person confirms it
            bool isNameConfirmed = isTextMessage
                && text == BotTexts.ConfirmNameButton
                && IsUsableName(user.FirstName);

            bool isNameTyped = isTextMessage
                && text != BotTexts.ConfirmNameButton
                && !text.StartsWith("/")
                && text.Length <= MaxNameLength;

            if (isNameTyped)
            {
                string[] nameParts = text.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                user.FirstName = nameParts[0];
                user.LastName = nameParts.Length > 1 ? nameParts[1].Trim() : null;
            }
            else if (!isNameConfirmed)
            {
                await AskNameAsync(user);

                return;
            }

            // Admins come from configuration; an invitation link tells the role of the others
            TelegramUserRole? knownRole = user.Role == TelegramUserRole.Admin
                ? TelegramUserRole.Admin
                : RoleOfStartPayload(PendingStartPayload(user));

            if (knownRole is not null)
            {
                user.Role = knownRole.Value;
                await CompleteRegistrationAsync(user);

                return;
            }

            user.CurrentRegistrationStep = RegistrationStep.WaitingForRole;
            await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);
            await SendAsync(user, BotTexts.AskRole, RoleKeyboard());
        }

        private async ValueTask AskNameAsync(TelegramUser user)
        {
            if (IsUsableName(user.FirstName))
            {
                await SendAsync(
                    user,
                    BotTexts.AskNameConfirmation(user.FullName),
                    ConfirmNameKeyboard());
            }
            else
            {
                await SendAsync(user, BotTexts.AskFullName, new ReplyKeyboardRemove());
            }
        }

        private async ValueTask ReceiveRoleAsync(TelegramUser user, string text)
        {
            switch (text)
            {
                case BotTexts.RoleStudentButton:
                    user.Role = TelegramUserRole.Student;
                    break;

                case BotTexts.RoleParentButton:
                    user.Role = TelegramUserRole.Parent;
                    break;

                default:
                    await SendAsync(user, BotTexts.AskRole, RoleKeyboard());
                    return;
            }

            await CompleteRegistrationAsync(user);
        }

        private async ValueTask CompleteRegistrationAsync(TelegramUser user)
        {
            string startPayload = PendingStartPayload(user);
            user.CurrentRegistrationStep = RegistrationStep.Completed;
            user.IsFullyRegistered = true;
            user.RegisteredAt = DateTime.UtcNow;
            user.ConversationState = ConversationState.None;
            user.ConversationData = null;
            await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);

            // Someone who came by a link is taken straight to what the link was for,
            // so the general "what to do next" hint would only be noise
            string text = user.Role == TelegramUserRole.Parent && startPayload is null
                ? BotTexts.ParentRegistrationCompleted(user.FirstName)
                : BotTexts.RegistrationCompleted(user.FirstName);

            await SendMenuAsync(user, text);

            if (startPayload is not null)
            {
                await ApplyStartPayloadAsync(user, startPayload);
            }
        }

        // An invitation link opened before registering is kept until registration is done.
        private async ValueTask RememberStartPayloadAsync(
            TelegramUser user,
            TelegramUserMessageType messageType,
            string text)
        {
            if (messageType != TelegramUserMessageType.Text ||
                !TryGetStartPayload(text, out string payload) ||
                payload is null ||
                PendingStartPayload(user) == payload)
            {
                return;
            }

            user.ConversationState = ConversationState.PendingStart;
            user.ConversationData = payload;
            await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);
        }

        private static string PendingStartPayload(TelegramUser user) =>
            user.ConversationState == ConversationState.PendingStart
                ? user.ConversationData
                : null;

        // Telegram names can be anything; one that has no letters is not offered as a real name
        private static bool IsUsableName(string name) =>
            !string.IsNullOrWhiteSpace(name) && name.Count(char.IsLetter) >= 2;
    }
}
