// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Brokers.Telegrams;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Services.Schedulings;
using ExamsBot.Tests.Flows;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Panels
{
    /// <summary>
    /// Starts the whole application in memory, exactly as Program builds it, with only
    /// Telegram faked and the database pointed at a temporary file.
    /// </summary>
    public sealed class PanelFactory : WebApplicationFactory<Program>
    {
        public const long Admin = 1001;

        private readonly string databasePath = Path.Combine(
            Path.GetTempPath(),
            $"examsbot-panel-tests-{Guid.NewGuid():N}.db");

        private readonly FakeTelegramBroker telegramBroker = new FakeTelegramBroker();
        private int lastMessageId;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["ConnectionStrings:DefaultConnection"] = $"Data Source={this.databasePath}",
                    ["AdminTelegramIds:0"] = Admin.ToString(),
                    ["AdminPanel:Url"] = "http://panel.test"
                }));

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ITelegramBroker>();
                services.AddSingleton<ITelegramBroker>(this.telegramBroker);

                // Scheduled tasks must not send messages in the middle of a test
                ServiceDescriptor scheduler = services.Single(descriptor =>
                    descriptor.ImplementationType == typeof(BotScheduler));

                services.Remove(scheduler);
            });
        }

        // ------------------------------------------------------------------ the bot side

        public Task<List<SentMessage>> SendTextAsync(long telegramId, string text) =>
            SendAsync(new Update { Message = CreateMessage(telegramId, message => message.Text = text) });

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

        public FakeTelegramBroker TelegramBroker => this.telegramBroker;

        // Sends the answers, then presses "confirm" under the preview the bot shows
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

            await SendAsync(new Update
            {
                Message = CreateMessage(telegramId, message => message.Contact = new Contact
                {
                    PhoneNumber = phoneNumber,
                    UserId = telegramId,
                    FirstName = "Contact"
                })
            });

            await SendTextAsync(telegramId, fullName);

            if (roleButton is not null)
            {
                await SendTextAsync(telegramId, roleButton);
            }
        }

        // Messages the bot has sent since the last update was handled (panel actions included)
        public List<SentMessage> TakeSentMessages()
        {
            List<SentMessage> messages = this.telegramBroker.SentMessages.ToList();
            this.telegramBroker.SentMessages.Clear();

            return messages;
        }

        // ------------------------------------------------------------------ the panel side

        // A browser-like client: keeps cookies; follows redirects unless told not to
        public PanelClient CreatePanelClient(bool followRedirects = true) =>
            new PanelClient(CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = followRedirects
            }));

        // Registers the admin in the bot (once) and signs a new client in with a fresh code
        public async Task<PanelClient> CreateSignedInClientAsync()
        {
            PanelClient client = CreatePanelClient();
            string code = await RequestLoginCodeAsync();
            string page = await client.PostFormAsync("/login", "/login", ("code", code));
            Assert.Contains("Bosh sahifa", page);

            return client;
        }

        public async Task<string> RequestLoginCodeAsync()
        {
            // Starts the application if this is the first thing a test does
            _ = Services;

            List<SentMessage> replies = await SendTextAsync(Admin, BotTexts.WebPanelButton);

            if (replies.Single().Text == BotTexts.Welcome)
            {
                await RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
                replies = await SendTextAsync(Admin, BotTexts.WebPanelButton);
            }

            Match match = Regex.Match(replies.Single().Text, @"\b\d{8}\b");
            Assert.True(match.Success, $"No sign-in code in: {replies.Single().Text}");

            return match.Value;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            SqliteConnection.ClearAllPools();

            if (System.IO.File.Exists(this.databasePath))
            {
                System.IO.File.Delete(this.databasePath);
            }
        }

        private async Task<List<SentMessage>> SendAsync(Update update)
        {
            _ = Services;
            this.telegramBroker.SentMessages.Clear();
            await this.telegramBroker.EventHandler(update);

            return TakeSentMessages();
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
    }

    /// <summary>
    /// What a person does in the panel: open pages and submit their forms.
    /// Page text is returned HTML-decoded, so tests can look for the words a person would read.
    /// </summary>
    public sealed class PanelClient
    {
        private readonly HttpClient httpClient;

        public PanelClient(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public Task<HttpResponseMessage> GetResponseAsync(string url) =>
            this.httpClient.GetAsync(url);

        public async Task<string> GetAsync(string url)
        {
            HttpResponseMessage response = await this.httpClient.GetAsync(url);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        }

        // Opens formPageUrl to get its anti-forgery token, like a browser showing the form,
        // then posts the fields to postUrl. Returns the page shown afterwards.
        public async Task<string> PostFormAsync(
            string formPageUrl,
            string postUrl,
            params (string Name, string Value)[] fields)
        {
            HttpResponseMessage response = await PostFormForResponseAsync(formPageUrl, postUrl, fields);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        }

        public async Task<HttpResponseMessage> PostFormForResponseAsync(
            string formPageUrl,
            string postUrl,
            params (string Name, string Value)[] fields)
        {
            string formPage = await (await this.httpClient.GetAsync(formPageUrl)).Content.ReadAsStringAsync();

            Match token = Regex.Match(
                formPage,
                @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");

            Assert.True(token.Success, $"No anti-forgery token on {formPageUrl}");

            var form = fields
                .Select(field => new KeyValuePair<string, string>(field.Name, field.Value))
                .Append(new KeyValuePair<string, string>("__RequestVerificationToken", token.Groups[1].Value));

            return await this.httpClient.PostAsync(postUrl, new FormUrlEncodedContent(form));
        }
    }
}
