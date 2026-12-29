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
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Flows
{
    public class ParentFlowTests
    {
        private const long Admin = 1001;
        private const long Child = 3003;
        private const long Sibling = 3004;
        private const long Parent = 5005;
        private const long Stranger = 6006;

        [Fact]
        public async Task ShouldRegisterParentWithParentMenu()
        {
            using var bot = new BotHarness(Admin);
            await bot.SendTextAsync(Parent, "/start");
            await bot.SendContactAsync(Parent, "+998905000005");

            List<SentMessage> roleQuestion = await bot.SendTextAsync(Parent, "Dilnoza Parentova");
            List<SentMessage> repeatedQuestion = await bot.SendTextAsync(Parent, "nimadir");
            List<SentMessage> completed = await bot.SendTextAsync(Parent, BotTexts.RoleParentButton);

            Assert.Equal(BotTexts.AskRole, Assert.Single(roleQuestion).Text);
            Assert.Equal(BotTexts.AskRole, Assert.Single(repeatedQuestion).Text);

            SentMessage reply = Assert.Single(completed);
            Assert.Equal(BotTexts.ParentRegistrationCompleted("Dilnoza"), reply.Text);
            List<string> buttons = ButtonLabels(reply);
            Assert.Contains(BotTexts.MyChildrenButton, buttons);
            Assert.Contains(BotTexts.AddChildButton, buttons);
            Assert.DoesNotContain(BotTexts.SubmitAnswersButton, buttons);
        }

        [Fact]
        public async Task ShouldKeepParentWithoutChildrenOutOfOtherStudentsResults()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Child, "+998903000003", "Sardor Studentov");
            await bot.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);
            await bot.RegisterAsync(Stranger, "+998906000006", "Begona Otaev", BotTexts.RoleParentButton);

            string code = EightDigitCode((await bot.SendTextAsync(Child, BotTexts.ParentCodeButton)).Single().Text);
            await bot.SendTextAsync(Parent, BotTexts.AddChildButton);
            await bot.SendTextAsync(Parent, code);
            InlineKeyboardButton childButton = Assert.Single(InlineButtons(
                (await bot.SendTextAsync(Parent, BotTexts.MyChildrenButton)).Single()));

            List<SentMessage> strangerList = await bot.SendTextAsync(Stranger, BotTexts.MyChildrenButton);
            List<SentMessage> strangerPress = await bot.PressAsync(Stranger, childButton.CallbackData);
            List<SentMessage> studentPress = await bot.PressAsync(Child, childButton.CallbackData);

            Assert.Equal(BotTexts.NoChildren, Assert.Single(strangerList).Text);
            Assert.Equal(BotTexts.NotFound, Assert.Single(strangerPress).Text);
            Assert.Empty(studentPress);
        }

        [Fact]
        public async Task ShouldRunWholeParentFlow()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Child, "+998903000003", "Sardor Studentov");
            await bot.RegisterAsync(Sibling, "+998903000004", "Sevara Studentova");
            await bot.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);

            // Each student has a stable personal code for parents
            string childCode = EightDigitCode((await bot.SendTextAsync(Child, BotTexts.ParentCodeButton)).Single().Text);
            string sameCode = EightDigitCode((await bot.SendTextAsync(Child, BotTexts.ParentCodeButton)).Single().Text);
            string siblingCode = EightDigitCode((await bot.SendTextAsync(Sibling, BotTexts.ParentCodeButton)).Single().Text);
            Assert.Equal(childCode, sameCode);
            Assert.NotEqual(childCode, siblingCode);

            // Parent links the first child
            await bot.SendTextAsync(Parent, BotTexts.AddChildButton);
            List<SentMessage> replies = await bot.SendTextAsync(Parent, "00000000");
            Assert.Equal(BotTexts.ChildNotFound, Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Parent, childCode);
            Assert.Contains(replies, m => m.ChatId == Parent && m.Text == BotTexts.ChildLinked("Sardor Studentov"));
            Assert.Contains(replies, m => m.ChatId == Child && m.Text == BotTexts.ParentLinkedNotification("Dilnoza Parentova"));

            await bot.SendTextAsync(Parent, BotTexts.AddChildButton);
            replies = await bot.SendTextAsync(Parent, childCode);
            Assert.Equal(BotTexts.ChildAlreadyLinked("Sardor Studentov"), Assert.Single(replies).Text);

            // ...and the second one
            await bot.SendTextAsync(Parent, BotTexts.AddChildButton);
            await bot.SendTextAsync(Parent, siblingCode);

            replies = await bot.SendTextAsync(Parent, BotTexts.MyChildrenButton);
            List<InlineKeyboardButton> childButtons = InlineButtons(Assert.Single(replies));
            Assert.Equal(new[] { "Sardor Studentov", "Sevara Studentova" }, childButtons.Select(b => b.Text));

            // One message holds everything about the child: results, attendance and payments
            replies = await bot.PressAsync(Parent, childButtons[0].CallbackData);
            string childCard = Assert.Single(replies).Text;
            Assert.StartsWith(BotTexts.ChildNoResults("Sardor Studentov"), childCard);
            Assert.Contains("Davomat", childCard);
            Assert.Contains("To'lovlar", childCard);

            // Both children are in a group that gets an exam
            await bot.SendTextAsync(Admin, BotTexts.CreateGroupButton);
            string joinCode = SixDigitCode((await bot.SendTextAsync(Admin, "9-A")).Single().Text);

            foreach (long student in new[] { Child, Sibling })
            {
                await bot.SendTextAsync(student, BotTexts.JoinGroupButton);
                await bot.SendTextAsync(student, joinCode);
            }

            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Algebra");
            replies = await bot.SendTextAsync(Admin, "abcda");
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);
            string testKey = SixDigitCode(replies.Single(m => m.ChatId == Admin).Text);

            // Only the first child submits: the parent hears about it at once
            await bot.SendTextAsync(Child, BotTexts.SubmitAnswersButton);
            await bot.SendTextAsync(Child, testKey);
            replies = await bot.SubmitAnswersAsync(Child, "abcdb");

            SentMessage submitted = Assert.Single(replies, m => m.ChatId == Parent);
            Assert.Contains("Sardor Studentov", submitted.Text);
            Assert.Contains("4 / 5", submitted.Text);
            Assert.Contains("80%", submitted.Text);
            Assert.DoesNotContain("Xato savollar", submitted.Text);

            // While the exam is open the parent cannot see the mistakes either
            replies = await bot.PressAsync(Parent, childButtons[0].CallbackData);
            Assert.Contains("Algebra — 4/5 (80%)", replies[0].Text);
            Assert.Contains("test yopilgach", replies[0].Text);

            // Closing the exam sends the final report and the missed-exam notice
            replies = await bot.SendTextAsync(Admin, BotTexts.MyExamsButton);
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);
            InlineKeyboardButton closeButton = InlineButtons(replies.Single())
                .Single(button => button.Text == BotTexts.CloseExamButton);

            replies = await bot.PressAsync(Admin, closeButton.CallbackData);
            List<string> parentMessages = replies.Where(m => m.ChatId == Parent).Select(m => m.Text).ToList();
            Assert.Equal(2, parentMessages.Count);

            string report = Assert.Single(parentMessages, text => text.Contains("Sardor Studentov"));
            Assert.Contains("O'rni: 1 / 1", report);
            Assert.Contains("Xato savollar: 5", report);

            Assert.Contains(BotTexts.ChildMissedExam("Sevara Studentova", "Algebra"), parentMessages);

            // Weekly report: one message covering both children, sent once per week
            DateTime reportTime = DateTime.UtcNow.AddHours(1);
            replies = await bot.SendWeeklyParentReportsAsync(reportTime);
            SentMessage weekly = Assert.Single(replies);
            Assert.Equal(Parent, weekly.ChatId);
            Assert.Contains("Haftalik hisobot", weekly.Text);
            Assert.Contains("👤 Sardor Studentov\n• Algebra — 4/5 (80%)\n📊 O'rtacha natija: 80%", weekly.Text);
            Assert.Contains("👤 Sevara Studentova\n⚠️ Topshirilmagan testlar: 1", weekly.Text);

            Assert.Empty(await bot.SendWeeklyParentReportsAsync(reportTime.AddMinutes(15)));

            // Next week nothing happened, so no report is sent
            Assert.Empty(await bot.SendWeeklyParentReportsAsync(reportTime.AddDays(8)));
        }

        [Theory]
        [InlineData("2026-12-20T13:00:00Z", true)]   // Sunday 18:00 in Tashkent
        [InlineData("2026-12-20T16:59:00Z", true)]   // Sunday 21:59
        [InlineData("2026-12-20T12:59:00Z", false)]  // Sunday 17:59
        [InlineData("2026-12-20T17:00:00Z", false)]  // Sunday 22:00
        [InlineData("2026-12-19T20:00:00Z", false)]  // Sunday 01:00
        [InlineData("2026-12-21T14:00:00Z", false)]  // Monday 19:00
        public void ShouldSendWeeklyReportsOnlyOnSundayEveningTashkentTime(string utc, bool expected)
        {
            DateTimeOffset now = DateTimeOffset.Parse(utc);

            Assert.Equal(expected, BotScheduler.IsReportWindow(now));
        }

        private static string SixDigitCode(string text) => Code(text, 6);
        private static string EightDigitCode(string text) => Code(text, 8);

        private static string Code(string text, int digits)
        {
            Match match = Regex.Match(text, $@"\b\d{{{digits}}}\b");
            Assert.True(match.Success, $"No {digits}-digit code in: {text}");

            return match.Value;
        }

        private static List<string> ButtonLabels(SentMessage message)
        {
            var keyboard = Assert.IsType<ReplyKeyboardMarkup>(message.ReplyMarkup);

            return keyboard.Keyboard.SelectMany(row => row).Select(button => button.Text).ToList();
        }

        private static List<InlineKeyboardButton> InlineButtons(SentMessage message)
        {
            var keyboard = Assert.IsType<InlineKeyboardMarkup>(message.ReplyMarkup);

            return keyboard.InlineKeyboard.SelectMany(row => row).ToList();
        }
    }
}
