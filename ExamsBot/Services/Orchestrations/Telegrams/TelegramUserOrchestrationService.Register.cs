// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Models.TelegramUsers;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const int MaxNameLength = 100;

        // Registration: 1) share own phone number, 2) send full name,
        // 3) choose student or parent (teachers are appointed by an admin later).
        private async ValueTask RegisterAsync(TelegramUserMessage telegramUserMessage)
        {
            TelegramUser user = telegramUserMessage.TelegramUser;
            string text = telegramUserMessage.MessageText?.Trim();

            if (string.IsNullOrWhiteSpace(user.PhoneNumber))
            {
                if (telegramUserMessage.MessageType == TelegramUserMessageType.Contact &&
                    !string.IsNullOrWhiteSpace(text))
                {
                    // TelegramService carries the shared phone number as the message text
                    user.PhoneNumber = text;
                    user.CurrentRegistrationStep = RegistrationStep.WaitingForFullName;
                    await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);
                    await SendAsync(user, BotTexts.AskFullName, new ReplyKeyboardRemove());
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

            bool isValidName = telegramUserMessage.MessageType == TelegramUserMessageType.Text
                && !string.IsNullOrWhiteSpace(text)
                && !text.StartsWith("/")
                && text.Length <= MaxNameLength;

            if (!isValidName)
            {
                await SendAsync(user, BotTexts.AskFullName, new ReplyKeyboardRemove());

                return;
            }

            string[] nameParts = text.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            user.FirstName = nameParts[0];
            user.LastName = nameParts.Length > 1 ? nameParts[1].Trim() : null;

            // Admins come from configuration, so they are not asked for a role
            if (user.Role == TelegramUserRole.Admin)
            {
                await CompleteRegistrationAsync(user);

                return;
            }

            user.CurrentRegistrationStep = RegistrationStep.WaitingForRole;
            await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);
            await SendAsync(user, BotTexts.AskRole, RoleKeyboard());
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
            user.CurrentRegistrationStep = RegistrationStep.Completed;
            user.IsFullyRegistered = true;
            user.RegisteredAt = DateTime.UtcNow;
            await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);

            string text = user.Role == TelegramUserRole.Parent
                ? BotTexts.ParentRegistrationCompleted(user.FirstName)
                : BotTexts.RegistrationCompleted(user.FirstName);

            await SendMenuAsync(user, text);
        }
    }
}
