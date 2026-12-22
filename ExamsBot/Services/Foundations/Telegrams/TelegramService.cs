// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Models.TelegramUsers;
using System.Threading.Tasks;
using System;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types;
using ExamsBot.Brokers.Telegrams;

namespace ExamsBot.Services.Foundations.Telegrams
{
    public class TelegramService : ITelegramService
    {
        private readonly ITelegramBroker telegramBroker;

        public TelegramService(ITelegramBroker telegramBroker)
        {
            this.telegramBroker = telegramBroker;
        }

        public void RegisterTelegramEventHandler(
            Func<TelegramUserMessage, ValueTask> eventHandler)
        {
            this.telegramBroker.RegisterTelegramEventHandler(async message =>
                await ProcessTelegramTaskAsync(message, eventHandler));
        }

        private async ValueTask ProcessTelegramTaskAsync(
            Update update, 
            Func<TelegramUserMessage, ValueTask> eventHandler)
        {
            if (update.Type == UpdateType.Message && update.Message != null && update.Message.From != null)
            {
                var telegramUser = new TelegramUser
                {
                    Id = Guid.NewGuid(),
                    TelegramId = update.Message.From.Id,
                    FirstName = update.Message.From.FirstName ?? string.Empty,
                    LastName = update.Message.From.LastName,
                    Username = update.Message.From.Username,
                    Role = TelegramUserRole.Student,
                    CreatedAt = DateTime.UtcNow,
                    RegisteredAt = DateTime.UtcNow,
                    LastActive = DateTime.UtcNow
                };

                var telegramUserMessage = new TelegramUserMessage
                {
                    TelegramUserMessageId = Guid.NewGuid(),
                    TelegramUserId = telegramUser.Id,
                    MessageId = update.Message.MessageId,
                    ChatId = update.Message.Chat.Id,
                    MessageText = update.Message.Text,
                    MessageType = TelegramUserMessageType.Text,
                    Direction = MessageDirection.Incoming,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                await eventHandler(telegramUserMessage);
            }
        }

        public async ValueTask<Message> SendMessageAsync(
            long userTelegramId,
            string message,
            int? replyToMessageId = null,
            ParseMode? parseMode = null,
            IReplyMarkup replyMarkup = null)
        {
            return await this.telegramBroker.SendTextMessageAsync(
                    userTelegramId: userTelegramId,
                    message: message,
                    replyToMessageId: replyToMessageId,
                    parseMode: parseMode,
                    replyMarkup: replyMarkup);

        }

        public async ValueTask DeleteMessageAsync(
            long userTelegramId,
            int messageId)
        {
            await this.telegramBroker.DeleteMessageAsync(
               userTelegramId: userTelegramId,
               messageId: messageId);
        }
    }
}

