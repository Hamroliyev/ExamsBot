// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Models.TelegramUsers;
using System.Threading.Tasks;
using System;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private async ValueTask<bool> TestAsync(TelegramUserMessage telegramUserMessage)
        {
            if (telegramUserMessage.MessageText == speakCommand)
            {
                var markup = TestMarkup();

                WebAppInfo url = new WebAppInfo()
                {
                    Url = "https://elsaspeak.com/en/ai/?variant=B"
                };

                await this.telegramService.SendMessageAsync(
                    userTelegramId: telegramUserMessage.TelegramUser.TelegramId,
                    message: "Penguin Education 📝\n\n Speaking qilamiz.",
                    parseMode: ParseMode.Html,
                    replyMarkup: (InlineKeyboardMarkup)InlineKeyboardButton.WithWebApp("Launch Mini-Speak-App", url));

                return true;
            }
            else if (telegramUserMessage.TelegramUser.Role == TelegramUserRole.Teacher)
            {
                await SendTestAcceptanceMessage(telegramUserMessage);

                return true;
            }

            return false;
        }
        private async ValueTask SendTestAcceptanceMessage(TelegramUserMessage telegramUserMessage)
        {
            await this.telegramService.SendMessageAsync(
                    userTelegramId: this.adminTelegramId,
                    $"Penguin Education 🌚\n\nSiz habar qabul qilib oldingiz @{telegramUserMessage.TelegramUser.Username} dan\n\nHabar:\n{telegramUserMessage.MessageText}");

            long recipientId = telegramUserMessage.TelegramUser.TelegramId;
            _ = Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromSeconds(30));
                await this.telegramService.SendMessageAsync(
                   userTelegramId: recipientId,
                   "Penguin Education administration 😎\n\nBizga habaringiz yetib keldi, Katta raxmat.");
            });
        }

        private static ReplyKeyboardMarkup TestMarkup()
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
