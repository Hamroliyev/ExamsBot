// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Services.Schedulings;
using ExamsBot.Tests.Panels;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Flows
{
    public class CenterToolsTests
    {
        private const long Admin = 1001;
        private const long Sardor = 3003;
        private const long Parent = 5005;

        [Fact]
        public async Task ShouldSendTeachersCommentToStudentAndParents()
        {
            using var bot = new BotHarness(Admin);
            List<InlineKeyboardButton> card = await SetUpAnsweredExamAsync(bot);
            InlineKeyboardButton commentButton = card.Single(b => b.Text == BotTexts.CommentResultButton);

            // Pick the student from the exam's results
            List<SentMessage> replies = await bot.PressAsync(Admin, commentButton.CallbackData);
            InlineKeyboardButton resultButton = InlineButtons(replies.Single()).Single();
            Assert.Equal("Sardor Studentov — 4/5", resultButton.Text);

            replies = await bot.PressAsync(Admin, resultButton.CallbackData);
            Assert.Equal(BotTexts.AskResultComment("Sardor Studentov", "Algebra"), replies.Single().Text);

            replies = await bot.SendTextAsync(Admin, new string('x', 1001));
            Assert.Equal(BotTexts.ResultCommentTooLong, replies.Single().Text);

            // The comment reaches the student and the parent
            replies = await bot.SendTextAsync(Admin, "Yaxshi, lekin 5-savol mavzusini takrorlang.");
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.ResultCommentSaved("Sardor Studentov"));
            Assert.Contains(replies, m => m.ChatId == Sardor && m.Text.Contains("5-savol mavzusini takrorlang") && m.Text.Contains("Aziz Adminov"));
            Assert.Contains(replies, m => m.ChatId == Parent && m.Text.Contains("farzandingiz Sardor Studentov") && m.Text.Contains("5-savol mavzusini takrorlang"));

            // ...and stays with the result, for both of them
            Assert.Contains("💬 O'qituvchi: Yaxshi, lekin 5-savol", (await bot.SendTextAsync(Sardor, BotTexts.MyResultsButton)).Single().Text);
            Assert.Contains("💬 O'qituvchi: Yaxshi, lekin 5-savol", (await bot.SendTextAsync(Parent, BotTexts.MyChildrenButton)).Single().Text);

            // The list marks who already has a comment
            replies = await bot.PressAsync(Admin, commentButton.CallbackData);
            Assert.Equal("💬 Sardor Studentov — 4/5", InlineButtons(replies.Single()).Single().Text);

            // Students cannot comment
            Assert.Empty(await bot.PressAsync(Sardor, commentButton.CallbackData));
            Assert.Empty(await bot.PressAsync(Sardor, resultButton.CallbackData));
        }

        [Fact]
        public async Task ShouldSendDailySummaryToAdminsOncePerDay()
        {
            using var bot = new BotHarness(Admin);
            await SetUpAnsweredExamAsync(bot);
            await bot.SendTextAsync(Sardor, BotTexts.EnrollButton);
            await bot.SendTextAsync(Sardor, "Fizika");

            // Sardor and the parent registered today, one exam was answered, one lead waits
            List<SentMessage> replies = await bot.SendDailyAdminSummaryAsync(DateTime.UtcNow);
            SentMessage summary = replies.Single();
            Assert.Equal(Admin, summary.ChatId);
            Assert.Contains("Kunlik xulosa", summary.Text);
            Assert.Contains("Yangi ro'yxatdan o'tganlar: 3", summary.Text);
            Assert.Contains("Yangi lidlar: 1 (bog'lanish kutayotgani: 1)", summary.Text);
            Assert.Contains("Topshirilgan testlar: 1", summary.Text);
            Assert.Contains("Kiritilgan to'lovlar: 0 so'm (0 ta)", summary.Text);

            // The scheduler checks every minute, but the admins are written to once a day
            Assert.Empty(await bot.SendDailyAdminSummaryAsync(DateTime.UtcNow.AddMinutes(1)));
        }

        [Fact]
        public async Task ShouldNotSendDailySummaryWhenNothingHappened()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);

            // Five days later: nobody registered that day, and nothing waits for the admin
            Assert.Empty(await bot.SendDailyAdminSummaryAsync(DateTime.UtcNow.AddDays(5)));
        }

        [Theory]
        [InlineData("2026-12-22T15:00:00Z", true)]   // 20:00 in Tashkent
        [InlineData("2026-12-22T17:59:00Z", true)]   // 22:59
        [InlineData("2026-12-22T14:59:00Z", false)]  // 19:59
        [InlineData("2026-12-22T18:00:00Z", false)]  // 23:00
        public void ShouldSendDailySummaryOnlyInTheEvening(string utc, bool expected)
        {
            Assert.Equal(expected, BotScheduler.IsDailySummaryWindow(DateTimeOffset.Parse(utc)));
        }

        [Fact]
        public async Task ShouldUseContactAndPaymentDetailsSetInPanel()
        {
            using var factory = new PanelFactory();
            PanelClient client = await factory.CreateSignedInClientAsync();
            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");

            // Until the administration sets its own, the built-in contact text is shown
            Assert.Equal(BotTexts.Contact, (await factory.SendTextAsync(Sardor, BotTexts.ContactButton)).Single().Text);

            string page = await client.PostFormAsync(
                "/settings",
                "/settings",
                ("paymentDetails", "Karta: 8600 1234 5678 9012"),
                ("contactInfo", "Telefon: +998 71 200 00 00"));

            Assert.Contains("Sozlamalar saqlandi", page);
            Assert.Contains("Karta: 8600 1234 5678 9012", page);

            Assert.Equal(
                BotTexts.ContactWith("Telefon: +998 71 200 00 00"),
                (await factory.SendTextAsync(Sardor, BotTexts.ContactButton)).Single().Text);

            // A student who owes a fee sees how to pay, in "my payments" and in the reminder
            await factory.SendTextAsync(PanelFactory.Admin, BotTexts.CreateGroupButton);
            string joinCode = Regex.Match((await factory.SendTextAsync(PanelFactory.Admin, "9-A")).Single().Text, @"\b\d{6}\b").Value;
            await factory.SendTextAsync(Sardor, "/start g_" + joinCode);
            string groupUrl = "/groups/" + Regex.Match(await client.GetAsync("/groups"), @"href=""/groups/([0-9a-f-]{36})""").Groups[1].Value;
            await client.PostFormAsync(groupUrl, groupUrl + "?handler=Fee", ("monthlyFee", "400000"));

            string myPayments = (await factory.SendTextAsync(Sardor, BotTexts.MyPaymentsButton)).Single().Text;
            Assert.EndsWith("💳 To'lov uchun:\nKarta: 8600 1234 5678 9012", myPayments);

            List<SentMessage> replies = await factory.SendTextAsync(PanelFactory.Admin, BotTexts.PaymentsButton);
            replies = await factory.PressAsync(PanelFactory.Admin, InlineButtons(replies.Single())[1].CallbackData);
            replies = await factory.PressAsync(PanelFactory.Admin, InlineButtons(replies.Single()).Single().CallbackData);
            Assert.EndsWith("Karta: 8600 1234 5678 9012", replies.Single(m => m.ChatId == Sardor).Text);

            // Clearing a setting brings the built-in text back; a too long one is refused
            await client.PostFormAsync("/settings", "/settings", ("paymentDetails", "Karta: 8600 1234 5678 9012"), ("contactInfo", ""));
            Assert.Equal(BotTexts.Contact, (await factory.SendTextAsync(Sardor, BotTexts.ContactButton)).Single().Text);

            page = await client.PostFormAsync("/settings", "/settings", ("paymentDetails", new string('x', 1001)), ("contactInfo", ""));
            Assert.Contains("Saqlab bo'lmadi", page);
        }

        // Admin's group 9-A with Sardor (who has a parent); exam "Algebra" (key "abcda") answered 4 of 5.
        // Returns the buttons of the exam's card.
        private static async Task<List<InlineKeyboardButton>> SetUpAnsweredExamAsync(BotHarness bot)
        {
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");
            await bot.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);

            await bot.SendTextAsync(Admin, BotTexts.CreateGroupButton);
            string joinCode = Regex.Match((await bot.SendTextAsync(Admin, "9-A")).Single().Text, @"\b\d{6}\b").Value;
            await bot.SendTextAsync(Sardor, "/start g_" + joinCode);

            string parentCode = Regex.Match((await bot.SendTextAsync(Sardor, BotTexts.ParentCodeButton)).Single().Text, @"\b\d{8}\b").Value;
            await bot.SendTextAsync(Parent, "/start p_" + parentCode);

            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Algebra");
            List<SentMessage> replies = await bot.SendTextAsync(Admin, "abcda");
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);
            await bot.PressAsync(Sardor, InlineButtons(replies.Single(m => m.ChatId == Sardor)).Single().CallbackData);
            await bot.SubmitAnswersAsync(Sardor, "abcdb");

            replies = await bot.SendTextAsync(Admin, BotTexts.MyExamsButton);
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);

            return InlineButtons(replies.Single());
        }

        private static List<InlineKeyboardButton> InlineButtons(SentMessage message)
        {
            var keyboard = Assert.IsType<InlineKeyboardMarkup>(message.ReplyMarkup);

            return keyboard.InlineKeyboard.SelectMany(row => row).ToList();
        }
    }
}
