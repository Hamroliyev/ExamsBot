// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Models.TelegramUsers;
using System.Threading.Tasks;
using System;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private async ValueTask<bool> FeedbackAsync(TelegramUserMessage telegramUserMessage)
        {
            if (telegramUserMessage.MessageText == feedbackCommand)
            {
                var markup = FeedbackMarkupEng();

                await this.telegramService.SendMessageAsync(
                    userTelegramId: telegramUserMessage.TelegramUser.TelegramId,
                    message: "Penguin Education 📝\n\nMy dear friend, leave your feedback as a message.",
                    replyMarkup: markup);

                return true;
            }
            else if (telegramUserMessage.TelegramUser.Role == TelegramUserRole.Teacher)
            {
                await SendfeedbackAcceptanceMessage(telegramUserMessage);

                return true;
            }

            return false;
        }

        private async ValueTask SendfeedbackAcceptanceMessage(TelegramUserMessage telegramUserMessage)
        {
            await this.telegramService.SendMessageAsync(
                    userTelegramId: this.adminTelegramId,
                    $"Penguin Education 🌚\n\nYou have a recieved a review from @{telegramUserMessage.TelegramUser.Username}\n\nFeedback:\n{telegramUserMessage.MessageText}");

            await this.telegramService.SendMessageAsync(
               userTelegramId: telegramUserMessage.TelegramUser.TelegramId,
               "Penguin Education 🌚\n\nYour review has been accepted😁");

            long recipientId = telegramUserMessage.TelegramUser.TelegramId;
            _ = Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromSeconds(30));
                await this.telegramService.SendMessageAsync(
                   userTelegramId: recipientId,
                   "Penguin Education administration 😎\n\nWe thank you for your feedback, have a nice day.");
            });
        }

        private static ReplyKeyboardMarkup FeedbackMarkupEng()
        {
            return new ReplyKeyboardMarkup(new KeyboardButton[][]
            {
                new KeyboardButton[]
                {
                    new KeyboardButton("⬅️Menu")
                },
            })
            {
                ResizeKeyboard = true
            };
        }
    }
}
