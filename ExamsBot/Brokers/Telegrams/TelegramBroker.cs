// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Brokers.Telegrams
{
    public class TelegramBroker : ITelegramBroker
    {
        private readonly ITelegramBotClient telegramBotClient;
        private readonly IConfiguration configuration;
        private Func<Update, ValueTask> eventHandler;

        public TelegramBroker(IConfiguration configuration)
        {
            this.configuration = configuration;
            string token = this.configuration["BotConfiguration:BotToken"];

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException(
                    "Bot token is not configured. Set it with: " +
                    "dotnet user-secrets set \"BotConfiguration:BotToken\" \"<token>\" " +
                    "or the BotConfiguration__BotToken environment variable.");
            }

            this.telegramBotClient = new TelegramBotClient(token);
            this.InitializeReceiver();
        }

        public void RegisterTelegramEventHandler(Func<Update, ValueTask> eventHandler) =>
            this.eventHandler = eventHandler ?? throw new ArgumentNullException(nameof(eventHandler));

        public async ValueTask<Message> SendTextMessageAsync(
            long userTelegramId,
            string message,
            int? replyToMessageId = null,
            ParseMode? parseMode = null,
            IReplyMarkup replyMarkup = null)
        {
            ValidateMessage(message);

            return await this.telegramBotClient.SendTextMessageAsync(
                chatId: userTelegramId,
                text: message,
                parseMode: parseMode,
                replyToMessageId: replyToMessageId,
                replyMarkup: replyMarkup);
        }

        public async ValueTask DeleteMessageAsync(
            long userTelegramId,
            int messageId)
        {
            ValidateTelegramId(userTelegramId);
            ValidateMessageId(messageId);

            await this.telegramBotClient.DeleteMessageAsync(
                chatId: userTelegramId,
                messageId: messageId);
        }

        public async ValueTask AnswerCallbackQueryAsync(string callbackQueryId) =>
            await this.telegramBotClient.AnswerCallbackQueryAsync(callbackQueryId);

        public async ValueTask EditMessageTextAsync(
            long userTelegramId,
            int messageId,
            string message,
            InlineKeyboardMarkup replyMarkup = null)
        {
            ValidateMessage(message);
            ValidateMessageId(messageId);

            await this.telegramBotClient.EditMessageTextAsync(
                chatId: userTelegramId,
                messageId: messageId,
                text: message,
                replyMarkup: replyMarkup);
        }

        private void InitializeReceiver()
        {
            ReceiverOptions receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery },
                ThrowPendingUpdates = true // Drop pending updates on bot restart
            };

            this.telegramBotClient.StartReceiving(
                updateHandler: HandleUpdateAsync,
                pollingErrorHandler: HandlePollingErrorAsync,
                receiverOptions: receiverOptions,
                cancellationToken: default);
        }

        private async Task HandleUpdateAsync(
            ITelegramBotClient botClient,
            Update update,
            CancellationToken cancellationToken)
        {
            if (this.eventHandler is not null)
            {
                await this.eventHandler(update);
            }
        }

        private static Task HandlePollingErrorAsync(
            ITelegramBotClient botClient,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // Never rethrow here: a faulted error handler stops the polling loop for good.
            Console.Error.WriteLine(
                $"[ERROR] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - Telegram polling error: {exception}");

            return Task.CompletedTask;
        }

        private static void ValidateMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException(
                    "Message cannot be null or whitespace.",
                    nameof(message));

            if (message.Length > 4096)
                throw new ArgumentException(
                    "Message exceeds Telegram's 4096 character limit.",
                    nameof(message));
        }

        private static void ValidateTelegramId(long telegramId)
        {
            if (telegramId <= 0)
                throw new ArgumentException(
                    "Telegram ID must be positive.",
                    nameof(telegramId));
        }

        private static void ValidateMessageId(int messageId)
        {
            if (messageId <= 0)
                throw new ArgumentException(
                    "Message ID must be positive.",
                    nameof(messageId));
        }
    }
}
