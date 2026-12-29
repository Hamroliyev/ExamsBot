// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Tests.Panels;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Flows
{
    /// <summary>
    /// The things that let someone use the bot without typing codes or knowing formats.
    /// </summary>
    public class EasyBotTests
    {
        private const long Admin = 1001;
        private const long Student = 3003;
        private const long Parent = 5005;

        [Fact]
        public async Task ShouldJoinGroupByLinkWithoutTypingCodeOrChoosingRole()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);

            await bot.SendTextAsync(Admin, BotTexts.CreateGroupButton);
            string groupCreated = (await bot.SendTextAsync(Admin, "9-A")).Single().Text;
            string link = Link(groupCreated);
            Assert.StartsWith($"https://t.me/{FakeTelegramBroker.BotUsername}?start=g_", link);

            // A newcomer opens the link: Telegram sends "/start <payload>" for them
            List<SentMessage> replies = await bot.SendTextAsync(Student, StartMessage(link));
            Assert.Equal(BotTexts.Welcome, replies.Single().Text);

            // The bot offers the name Telegram already has, so nothing has to be typed
            replies = await bot.SendContactAsync(Student, "+998903000003");
            SentMessage nameQuestion = replies.Single();
            Assert.Equal(BotTexts.AskNameConfirmation($"Tg{Student}"), nameQuestion.Text);
            Assert.Equal(new[] { BotTexts.ConfirmNameButton }, ButtonLabels(nameQuestion));

            // One tap finishes registration and joins the group: the link already said "student"
            replies = await bot.SendTextAsync(Student, BotTexts.ConfirmNameButton);
            Assert.DoesNotContain(replies, m => m.Text == BotTexts.AskRole);
            Assert.Contains(replies, m => m.ChatId == Student && m.Text == BotTexts.RegistrationCompleted($"Tg{Student}"));
            Assert.Contains(replies, m => m.ChatId == Student && m.Text == BotTexts.JoinedGroup("9-A"));
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.StudentJoinedGroup($"Tg{Student}", "9-A"));

            Assert.Contains(BotTexts.SubmitAnswersButton, ButtonLabels((await bot.SendTextAsync(Student, "/start")).Single()));
        }

        [Fact]
        public async Task ShouldLinkParentByLinkSentByChild()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");

            string codeMessage = (await bot.SendTextAsync(Student, BotTexts.ParentCodeButton)).Single().Text;
            string link = Link(codeMessage);
            Assert.Contains("?start=p_", link);

            // The parent opens it, registers by typing a name, and is linked with no role question
            await bot.SendTextAsync(Parent, StartMessage(link));
            await bot.SendContactAsync(Parent, "+998905000005");
            List<SentMessage> replies = await bot.SendTextAsync(Parent, "Dilnoza Parentova");

            Assert.DoesNotContain(replies, m => m.Text == BotTexts.AskRole);
            Assert.Contains(replies, m => m.ChatId == Parent && m.Text == BotTexts.ChildLinked("Sardor Studentov"));
            Assert.Contains(replies, m => m.ChatId == Student && m.Text == BotTexts.ParentLinkedNotification("Dilnoza Parentova"));

            replies = await bot.SendTextAsync(Parent, BotTexts.MyChildrenButton);
            Assert.Contains("Sardor Studentov", replies.Single().Text);
        }

        [Fact]
        public async Task ShouldOpenExamByLinkAndRefuseLinksMeantForOthers()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");
            await bot.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);

            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Algebra");
            string examCreated = (await bot.SendTextAsync(Admin, "abcda")).Single().Text;
            string examLink = Link(examCreated);
            Assert.Contains("?start=t_", examLink);

            // A registered student goes straight to typing answers
            List<SentMessage> replies = await bot.SendTextAsync(Student, StartMessage(examLink));
            Assert.Equal(BotTexts.AskAnswers("Algebra", 5), replies.Single().Text);

            // A student link does nothing for a parent, and says why
            replies = await bot.SendTextAsync(Parent, StartMessage(examLink));
            Assert.Equal(BotTexts.LinkIsForOtherRole(TelegramUserRole.Student), replies.Single().Text);

            // An outdated link leaves the student where a code can simply be typed
            replies = await bot.SendTextAsync(Student, "/start t_000000");
            Assert.Equal(BotTexts.ExamNotFound, replies.Single().Text);

            replies = await bot.SendTextAsync(Student, Regex.Match(examCreated, @"\b\d{6}\b").Value);
            Assert.Equal(BotTexts.AskAnswers("Algebra", 5), replies.Single().Text);

            // A payload that is not ours is just "/start"
            replies = await bot.SendTextAsync(Student, "/start nimadir");
            Assert.Equal(BotTexts.MenuTitle, replies.Single().Text);
        }

        [Fact]
        public async Task ShouldShowAnswersForConfirmationBeforeGrading()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");

            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Algebra");
            string testKey = Regex.Match((await bot.SendTextAsync(Admin, "abcdabc")).Single().Text, @"\b\d{6}\b").Value;

            await bot.SendTextAsync(Student, BotTexts.SubmitAnswersButton);
            await bot.SendTextAsync(Student, testKey);

            // The answers come back laid out by question; nothing is graded and nobody is told yet
            List<SentMessage> replies = await bot.SendTextAsync(Student, "1a 3c 7c");
            SentMessage preview = replies.Single();
            Assert.Equal(Student, preview.ChatId);
            Assert.Contains("1-a   2-✗   3-c   4-✗   5-✗\n6-✗   7-c", preview.Text);
            Assert.Contains("Javobsiz qolgan savollar: 2, 4, 5, 6", preview.Text);
            List<InlineKeyboardButton> buttons = InlineButtons(preview);
            Assert.Equal(new[] { BotTexts.ConfirmAnswersButton, BotTexts.EditAnswersButton }, buttons.Select(b => b.Text));

            Assert.Equal(BotTexts.NoMyResults, (await OpenResultsAndReturnAsync(bot, testKey, "1a 3c 7c")).Text);

            // Typing again replaces the answers; "edit" asks for them again
            replies = await bot.SendTextAsync(Student, "abcdabd");
            Assert.Contains("1-a   2-b   3-c   4-d   5-a\n6-b   7-d", replies.Single().Text);
            Assert.DoesNotContain("Javobsiz", replies.Single().Text);

            replies = await bot.PressAsync(Student, buttons[1].CallbackData);
            Assert.Equal(BotTexts.AskAnswers("Algebra", 7), replies.Single().Text);

            // Only the confirmation grades the answers and tells the teacher
            replies = await bot.SendTextAsync(Student, "abcdabc");
            replies = await bot.PressAsync(Student, InlineButtons(replies.Single())[0].CallbackData);
            Assert.Contains(replies, m => m.ChatId == Student && m.Text.Contains("7 / 7") && m.Text.Contains("100%"));
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text.Contains("Sardor Studentov"));

            // A preview button pressed again cannot submit twice
            replies = await bot.PressAsync(Student, buttons[0].CallbackData);
            Assert.Equal(BotTexts.AnswersPreviewExpired, replies.Single().Text);
        }

        [Fact]
        public async Task ShouldStartSubmissionFromButtonUnderNewExamNotice()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");

            await bot.SendTextAsync(Admin, BotTexts.CreateGroupButton);
            string joinLink = Link((await bot.SendTextAsync(Admin, "9-A")).Single().Text);
            await bot.SendTextAsync(Student, StartMessage(joinLink));

            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Algebra");
            List<SentMessage> replies = await bot.SendTextAsync(Admin, "abcda");
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);

            InlineKeyboardButton submitButton = InlineButtons(replies.Single(m => m.ChatId == Student)).Single();

            replies = await bot.PressAsync(Student, submitButton.CallbackData);
            Assert.Equal(BotTexts.AskAnswers("Algebra", 5), replies.Single().Text);

            // The same button does nothing for someone who is not a student
            Assert.Empty(await bot.PressAsync(Admin, submitButton.CallbackData));
        }

        [Fact]
        public async Task ShouldKeepMainMenuShortAndOfferHelp()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");

            List<string> mainMenu = ButtonLabels((await bot.SendTextAsync(Student, "/start")).Single());
            Assert.True(mainMenu.Count <= 7, $"Main menu has {mainMenu.Count} buttons");
            Assert.Contains(BotTexts.SubmitAnswersButton, mainMenu);
            Assert.Contains(BotTexts.MoreButton, mainMenu);
            Assert.Contains(BotTexts.HelpButton, mainMenu);
            Assert.DoesNotContain(BotTexts.JoinGroupButton, mainMenu);

            // Rarely needed things are one tap away, and still work
            SentMessage more = (await bot.SendTextAsync(Student, BotTexts.MoreButton)).Single();
            Assert.Equal(BotTexts.MoreMenuTitle, more.Text);
            List<string> moreMenu = ButtonLabels(more);
            Assert.Contains(BotTexts.JoinGroupButton, moreMenu);
            Assert.Contains(BotTexts.ParentCodeButton, moreMenu);
            Assert.Contains(BotTexts.BackToMainButton, moreMenu);

            Assert.Equal(BotTexts.AskJoinCode, (await bot.SendTextAsync(Student, BotTexts.JoinGroupButton)).Single().Text);

            SentMessage back = (await bot.SendTextAsync(Student, BotTexts.BackToMainButton)).Single();
            Assert.Equal(BotTexts.MenuTitle, back.Text);
            Assert.Contains(BotTexts.SubmitAnswersButton, ButtonLabels(back));

            // Help is written for the person's own role, by button or by command
            Assert.Equal(BotTexts.Help(TelegramUserRole.Student), (await bot.SendTextAsync(Student, BotTexts.HelpButton)).Single().Text);
            Assert.Equal(BotTexts.Help(TelegramUserRole.Student), (await bot.SendTextAsync(Student, "/help")).Single().Text);

            // "/cancel" works like the cancel button
            await bot.SendTextAsync(Student, BotTexts.SubmitAnswersButton);
            Assert.Equal(BotTexts.Cancelled, (await bot.SendTextAsync(Student, "/cancel")).Single().Text);
        }

        [Theory]
        [InlineData(TelegramUserRole.Student)]
        [InlineData(TelegramUserRole.Parent)]
        [InlineData(TelegramUserRole.Teacher)]
        [InlineData(TelegramUserRole.Admin)]
        public void ShouldKeepHelpWithinOneTelegramMessage(TelegramUserRole role)
        {
            string help = BotTexts.Help(role);

            Assert.InRange(help.Length, 100, 1500);
        }

        [Fact]
        public void ShouldSetBotDescriptionAndCommandMenuOnStartup()
        {
            using var factory = new PanelFactory();
            _ = factory.Services;

            Assert.Equal(BotTexts.BotDescription, factory.TelegramBroker.Description);
            Assert.Equal(new[] { "start", "help", "cancel" }, factory.TelegramBroker.Commands);
        }

        // The student opens "my results" in the middle of confirming, then comes back to where they were
        private static async Task<SentMessage> OpenResultsAndReturnAsync(BotHarness bot, string testKey, string answers)
        {
            SentMessage results = (await bot.SendTextAsync(Student, BotTexts.MyResultsButton)).Single();
            await bot.SendTextAsync(Student, BotTexts.SubmitAnswersButton);
            await bot.SendTextAsync(Student, testKey);
            await bot.SendTextAsync(Student, answers);

            return results;
        }

        private static string Link(string text)
        {
            Match match = Regex.Match(text, @"https://t\.me/\S+");
            Assert.True(match.Success, $"No link in: {text}");

            return match.Value;
        }

        // What Telegram sends to the bot when a person opens an invitation link
        private static string StartMessage(string link) =>
            "/start " + link.Substring(link.IndexOf("?start=") + "?start=".Length);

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
