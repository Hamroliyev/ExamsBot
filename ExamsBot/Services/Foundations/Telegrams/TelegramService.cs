// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Brokers.Telegrams;
using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Models.TelegramUsers;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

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
            this.telegramBroker.RegisterTelegramEventHandler(async update =>
                await ProcessTelegramTaskAsync(update, eventHandler));
        }

        private async ValueTask ProcessTelegramTaskAsync(
            Update update,
            Func<TelegramUserMessage, ValueTask> eventHandler)
        {
            TelegramUserMessage telegramUserMessage = update.Type switch
            {
                UpdateType.Message => MapMessage(update.Message),
                UpdateType.CallbackQuery => MapCallbackQuery(update.CallbackQuery),
                _ => null
            };

            if (telegramUserMessage is null)
            {
                return;
            }

            if (update.Type == UpdateType.CallbackQuery)
            {
                // Stops the loading spinner on the pressed inline button
                await this.telegramBroker.AnswerCallbackQueryAsync(update.CallbackQuery.Id);
            }

            await eventHandler(telegramUserMessage);
        }

        private static TelegramUserMessage MapMessage(Message message)
        {
            // The bot only talks to people in private chats
            if (message?.From is null ||
                message.From.IsBot ||
                message.Chat.Type != ChatType.Private)
            {
                return null;
            }

            TelegramUserMessageType messageType = message.Type switch
            {
                MessageType.Text => TelegramUserMessageType.Text,

                // Only accept the sender's own contact, not a forwarded one
                MessageType.Contact when message.Contact?.UserId == message.From.Id =>
                    TelegramUserMessageType.Contact,

                MessageType.Document => TelegramUserMessageType.Document,
                MessageType.Photo => TelegramUserMessageType.Photo,
                _ => TelegramUserMessageType.Unknown
            };

            // For contact messages the shared phone number is carried as the message text
            string messageText = messageType == TelegramUserMessageType.Contact
                ? message.Contact.PhoneNumber
                : message.Text;

            return CreateTelegramUserMessage(
                sender: message.From,
                chatId: message.Chat.Id,
                messageId: message.MessageId,
                messageText: messageText,
                messageType: messageType);
        }

        private static TelegramUserMessage MapCallbackQuery(CallbackQuery callbackQuery)
        {
            if (callbackQuery?.From is null ||
                string.IsNullOrWhiteSpace(callbackQuery.Data) ||
                (callbackQuery.Message is not null &&
                    callbackQuery.Message.Chat.Type != ChatType.Private))
            {
                return null;
            }

            return CreateTelegramUserMessage(
                sender: callbackQuery.From,
                chatId: callbackQuery.Message?.Chat.Id ?? callbackQuery.From.Id,
                messageId: callbackQuery.Message?.MessageId ?? 0,
                messageText: callbackQuery.Data,
                messageType: TelegramUserMessageType.Callback);
        }

        private static TelegramUserMessage CreateTelegramUserMessage(
            User sender,
            long chatId,
            long messageId,
            string messageText,
            TelegramUserMessageType messageType)
        {
            DateTime now = DateTime.UtcNow;

            var telegramUser = new TelegramUser
            {
                Id = Guid.NewGuid(),
                TelegramId = sender.Id,
                FirstName = string.IsNullOrWhiteSpace(sender.FirstName) ? "User" : sender.FirstName,
                LastName = sender.LastName,
                Username = sender.Username,
                Role = TelegramUserRole.Student,
                CreatedAt = now,
                RegisteredAt = now,
                LastActive = now
            };

            return new TelegramUserMessage
            {
                TelegramUserMessageId = Guid.NewGuid(),
                TelegramUserId = telegramUser.Id,
                TelegramUser = telegramUser,
                MessageId = messageId,
                ChatId = chatId,
                MessageText = messageText,
                MessageType = messageType,
                Direction = MessageDirection.Incoming,
                CreatedDate = now,
                UpdatedDate = now
            };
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

        public async ValueTask<string> RetrieveBotUsernameAsync() =>
            await this.telegramBroker.GetBotUsernameAsync();

        public async ValueTask ConfigureBotProfileAsync(
            string description,
            string shortDescription,
            IEnumerable<(string Command, string Description)> commands)
        {
            await this.telegramBroker.SetBotProfileAsync(description, shortDescription, commands);
        }

        public async ValueTask EditMessageAsync(
            long userTelegramId,
            int messageId,
            string message,
            InlineKeyboardMarkup replyMarkup = null)
        {
            await this.telegramBroker.EditMessageTextAsync(
                userTelegramId: userTelegramId,
                messageId: messageId,
                message: message,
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
