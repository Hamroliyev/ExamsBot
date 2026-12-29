// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Brokers.Telegrams;
using ExamsBot.Services.Foundations.Appeals;
using ExamsBot.Services.Foundations.Attendances;
using ExamsBot.Services.Foundations.CenterSettings;
using ExamsBot.Services.Foundations.Exams;
using ExamsBot.Services.Foundations.Groups;
using ExamsBot.Services.Foundations.Leads;
using ExamsBot.Services.Foundations.LoginCodes;
using ExamsBot.Services.Foundations.ParentStudentRelationships;
using ExamsBot.Services.Foundations.Payments;
using ExamsBot.Services.Foundations.GroupStudents;
using ExamsBot.Services.Foundations.Results;
using ExamsBot.Services.Foundations.StudentAssignments;
using ExamsBot.Services.Foundations.Telegrams;
using ExamsBot.Services.Foundations.TelegramUsers;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Services.Processings.Appeals;
using ExamsBot.Services.Processings.Attendances;
using ExamsBot.Services.Processings.CenterSettings;
using ExamsBot.Services.Processings.Exams;
using ExamsBot.Services.Processings.Groups;
using ExamsBot.Services.Processings.Leads;
using ExamsBot.Services.Processings.ParentStudentRelationships;
using ExamsBot.Services.Processings.Payments;
using ExamsBot.Services.Processings.Results;
using ExamsBot.Services.Processings.StudentAssignments;
using ExamsBot.Services.Processings.Telegrams;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Tests.Flows
{
    public class SentMessage
    {
        public long ChatId { get; set; }
        public string Text { get; set; }
        public IReplyMarkup ReplyMarkup { get; set; }

        // True when the bot changed an earlier message instead of sending a new one
        public bool IsEdit { get; set; }
    }

    public class FakeTelegramBroker : ITelegramBroker
    {
        public const string BotUsername = "test_bot";

        public Func<Update, ValueTask> EventHandler { get; private set; }

        // What the application set as the bot's profile, if it did
        public string Description { get; private set; }
        public List<string> Commands { get; } = new List<string>();
        public List<SentMessage> SentMessages { get; } = new List<SentMessage>();

        public void RegisterTelegramEventHandler(Func<Update, ValueTask> eventHandler) =>
            EventHandler = eventHandler;

        public ValueTask<Message> SendTextMessageAsync(
            long userTelegramId,
            string message,
            int? replyToMessageId = null,
            ParseMode? parseMode = null,
            IReplyMarkup replyMarkup = null)
        {
            SentMessages.Add(new SentMessage
            {
                ChatId = userTelegramId,
                Text = message,
                ReplyMarkup = replyMarkup
            });

            return new ValueTask<Message>(new Message());
        }

        public ValueTask DeleteMessageAsync(long userTelegramId, int messageId) => default;
        public ValueTask AnswerCallbackQueryAsync(string callbackQueryId) => default;
        public ValueTask<string> GetBotUsernameAsync() => new ValueTask<string>(BotUsername);

        public ValueTask SetBotProfileAsync(
            string description,
            string shortDescription,
            IEnumerable<(string Command, string Description)> commands)
        {
            Description = description;
            Commands.Clear();
            Commands.AddRange(commands.Select(command => command.Command));

            return default;
        }

        public ValueTask EditMessageTextAsync(
            long userTelegramId,
            int messageId,
            string message,
            InlineKeyboardMarkup replyMarkup = null)
        {
            SentMessages.Add(new SentMessage
            {
                ChatId = userTelegramId,
                Text = message,
                ReplyMarkup = replyMarkup,
                IsEdit = true
            });

            return default;
        }
    }

    /// <summary>
    /// Runs the real services against a temporary SQLite database, with only Telegram faked.
    /// Like the application, every update gets a fresh storage broker.
    /// </summary>
    public sealed class BotHarness : IDisposable
    {
        private readonly string databasePath;
        private readonly IConfiguration configuration;
        private readonly FakeTelegramBroker telegramBroker = new FakeTelegramBroker();
        private readonly ITelegramService telegramService;
        private readonly ILoginCodeService loginCodeService = new LoginCodeService(new DateTimeBroker());
        private int lastMessageId;

        public BotHarness(long adminTelegramId)
        {
            this.databasePath = Path.Combine(
                Path.GetTempPath(),
                $"examsbot-tests-{Guid.NewGuid():N}.db");

            this.configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["ConnectionStrings:DefaultConnection"] = $"Data Source={this.databasePath}",
                    ["AdminTelegramIds:0"] = adminTelegramId.ToString(),
                    ["AdminPanel:Url"] = "http://panel.test"
                })
                .Build();

            using (var storageBroker = new StorageBroker(this.configuration))
            {
                storageBroker.Database.Migrate();
            }

            this.telegramService = new TelegramService(this.telegramBroker);

            this.telegramService.RegisterTelegramEventHandler(async telegramUserMessage =>
            {
                using var storageBroker = new StorageBroker(this.configuration);

                await CreateOrchestrationService(storageBroker)
                    .ProcessTelegramUserAsync(telegramUserMessage);
            });
        }

        // Sends the admins' daily summary as the scheduler would at the given moment.
        // Returns the messages it sent.
        public async Task<List<SentMessage>> SendDailyAdminSummaryAsync(DateTime utcNow)
        {
            this.telegramBroker.SentMessages.Clear();

            using (var storageBroker = new StorageBroker(this.configuration))
            {
                await CreateOrchestrationService(storageBroker).SendDailyAdminSummaryAsync(utcNow);
            }

            return this.telegramBroker.SentMessages.ToList();
        }

        // Closes exams past their deadline as the scheduler would at the given moment.
        // Returns the messages it sent.
        public async Task<List<SentMessage>> CloseExpiredExamsAsync(DateTime utcNow)
        {
            this.telegramBroker.SentMessages.Clear();

            using (var storageBroker = new StorageBroker(this.configuration))
            {
                await CreateOrchestrationService(storageBroker).CloseExpiredExamsAsync(utcNow);
            }

            return this.telegramBroker.SentMessages.ToList();
        }

        // Runs the weekly parent report as the scheduler would at the given moment.
        // Returns the messages it sent.
        public async Task<List<SentMessage>> SendWeeklyParentReportsAsync(DateTime utcNow)
        {
            this.telegramBroker.SentMessages.Clear();

            using (var storageBroker = new StorageBroker(this.configuration))
            {
                await CreateOrchestrationService(storageBroker)
                    .SendWeeklyParentReportsAsync(utcNow);
            }

            return this.telegramBroker.SentMessages.ToList();
        }

        public Task<List<SentMessage>> SendTextAsync(long telegramId, string text) =>
            SendAsync(new Update { Message = CreateMessage(telegramId, message => message.Text = text) });

        public Task<List<SentMessage>> SendContactAsync(long telegramId, string phoneNumber, long? contactUserId = null) =>
            SendAsync(new Update
            {
                Message = CreateMessage(telegramId, message => message.Contact = new Contact
                {
                    PhoneNumber = phoneNumber,
                    UserId = contactUserId ?? telegramId,
                    FirstName = "Contact"
                })
            });

        public Task<List<SentMessage>> PressAsync(long telegramId, string callbackData) =>
            SendAsync(new Update
            {
                CallbackQuery = new CallbackQuery
                {
                    Id = Guid.NewGuid().ToString(),
                    From = CreateSender(telegramId),
                    Data = callbackData,
                    Message = CreateMessage(telegramId, message => message.Text = "buttons")
                }
            });

        // Admins (from configuration) are not asked for a role; pass roleButton: null for them.
        // Sends the answers, then presses "confirm" under the preview the bot shows.
        // Returns what the bot sent after the confirmation.
        public async Task<List<SentMessage>> SubmitAnswersAsync(long telegramId, string answers)
        {
            List<SentMessage> preview = await SendTextAsync(telegramId, answers);

            var buttons = (InlineKeyboardMarkup)preview.Single().ReplyMarkup;
            string confirm = buttons.InlineKeyboard.First().First().CallbackData;

            return await PressAsync(telegramId, confirm);
        }

        public async Task RegisterAsync(
            long telegramId,
            string phoneNumber,
            string fullName,
            string roleButton = BotTexts.RoleStudentButton)
        {
            await SendTextAsync(telegramId, "/start");
            await SendContactAsync(telegramId, phoneNumber);
            await SendTextAsync(telegramId, fullName);

            if (roleButton is not null)
            {
                await SendTextAsync(telegramId, roleButton);
            }
        }

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();

            if (System.IO.File.Exists(this.databasePath))
            {
                System.IO.File.Delete(this.databasePath);
            }
        }

        // Returns only the messages the bot sent while handling this update
        private async Task<List<SentMessage>> SendAsync(Update update)
        {
            this.telegramBroker.SentMessages.Clear();
            await this.telegramBroker.EventHandler(update);

            return this.telegramBroker.SentMessages.ToList();
        }

        private Message CreateMessage(long telegramId, Action<Message> fill)
        {
            var message = new Message
            {
                MessageId = ++this.lastMessageId,
                From = CreateSender(telegramId),
                Chat = new Chat { Id = telegramId, Type = ChatType.Private }
            };

            fill(message);

            return message;
        }

        private static User CreateSender(long telegramId) =>
            new User { Id = telegramId, FirstName = $"Tg{telegramId}", Username = $"user{telegramId}" };

        private ITelegramUserOrchestrationService CreateOrchestrationService(
            StorageBroker storageBroker)
        {
            var dateTimeBroker = new DateTimeBroker();
            var loggingBroker = new LoggingBroker(NullLogger<LoggingBroker>.Instance);

            return new TelegramUserOrchestrationService(
                this.telegramService,
                new TelegramUserProcessingService(
                    new TelegramUserService(storageBroker, dateTimeBroker, loggingBroker)),
                new GroupProcessingService(
                    new GroupService(storageBroker, dateTimeBroker, loggingBroker),
                    new GroupStudentService(storageBroker, dateTimeBroker, loggingBroker)),
                new ExamProcessingService(
                    new ExamService(storageBroker, dateTimeBroker, loggingBroker)),
                new StudentAssignmentProcessingService(
                    new StudentAssignmentService(storageBroker, dateTimeBroker, loggingBroker)),
                new ResultProcessingService(
                    new ResultService(storageBroker, dateTimeBroker, loggingBroker)),
                new ParentStudentRelationshipProcessingService(
                    new ParentStudentRelationshipService(storageBroker, dateTimeBroker, loggingBroker)),
                new AppealProcessingService(
                    new AppealService(storageBroker, dateTimeBroker, loggingBroker)),
                new AttendanceProcessingService(
                    new AttendanceService(storageBroker, dateTimeBroker, loggingBroker)),
                new PaymentProcessingService(
                    new PaymentService(storageBroker, dateTimeBroker, loggingBroker)),
                new LeadProcessingService(
                    new LeadService(storageBroker, dateTimeBroker, loggingBroker)),
                new CenterSettingProcessingService(
                    new CenterSettingService(storageBroker, dateTimeBroker, loggingBroker)),
                this.loginCodeService,
                loggingBroker,
                this.configuration);
        }
    }
}
