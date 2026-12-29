// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Brokers.Telegrams
{
    public interface ITelegramBroker
    {
        void RegisterTelegramEventHandler(Func<Update, ValueTask> eventHandler);

        ValueTask<Message> SendTextMessageAsync(
            long userTelegramId,
            string message,
            int? replyToMessageId = null,
            ParseMode? parseMode = null,
            IReplyMarkup replyMarkup = null);

        ValueTask DeleteMessageAsync(
            long userTelegramId,
            int messageId);

        ValueTask AnswerCallbackQueryAsync(string callbackQueryId);

        // The bot's own @username, without the "@"
        ValueTask<string> GetBotUsernameAsync();

        // What people see before they start the bot, and its "/" command menu
        ValueTask SetBotProfileAsync(
            string description,
            string shortDescription,
            IEnumerable<(string Command, string Description)> commands);

        ValueTask EditMessageTextAsync(
            long userTelegramId,
            int messageId,
            string message,
            InlineKeyboardMarkup replyMarkup = null);
    }
}
