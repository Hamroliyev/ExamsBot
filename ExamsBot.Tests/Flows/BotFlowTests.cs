// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Services.Orchestrations.Telegrams;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Flows
{
    public class BotFlowTests
    {
        private const long Admin = 1001;
        private const long Teacher = 2002;
        private const long Student = 3003;
        private const long Outsider = 4004;

        [Fact]
        public async Task ShouldAskUnregisteredUserToSharePhone()
        {
            using var bot = new BotHarness(Admin);

            List<SentMessage> replies = await bot.SendTextAsync(Student, "salom");

            SentMessage reply = Assert.Single(replies);
            Assert.Equal(BotTexts.Welcome, reply.Text);
            Assert.Contains(BotTexts.SharePhoneButton, ButtonLabels(reply));
        }

        [Fact]
        public async Task ShouldNotRegisterWithSomeoneElsesContact()
        {
            using var bot = new BotHarness(Admin);
            await bot.SendTextAsync(Student, "/start");

            List<SentMessage> replies =
                await bot.SendContactAsync(Student, "+998900000000", contactUserId: Outsider);

            Assert.Equal(BotTexts.Welcome, Assert.Single(replies).Text);
        }

        [Fact]
        public async Task ShouldGiveMenuByRoleAfterRegistration()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");

            List<string> adminButtons = ButtonLabels((await bot.SendTextAsync(Admin, "/start")).Single());
            List<string> studentButtons = ButtonLabels((await bot.SendTextAsync(Student, "/start")).Single());

            Assert.Contains(BotTexts.PaymentsButton, adminButtons);
            Assert.Contains(BotTexts.CreateExamButton, adminButtons);
            Assert.Contains(BotTexts.SubmitAnswersButton, studentButtons);
            Assert.DoesNotContain(BotTexts.CreateExamButton, studentButtons);
            Assert.DoesNotContain(BotTexts.AssignTeacherButton, studentButtons);
        }

        [Fact]
        public async Task ShouldNotLetStudentUseTeacherCommandsOrButtons()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");

            List<SentMessage> commandReplies = await bot.SendTextAsync(Student, BotTexts.CreateExamButton);
            List<SentMessage> callbackReplies = await bot.PressAsync(Student, "eg:none");

            Assert.Equal(BotTexts.UnknownCommand, Assert.Single(commandReplies).Text);
            Assert.Empty(callbackReplies);
        }

        [Fact]
        public async Task ShouldRunWholeExamFlow()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Teacher, "+998902000002", "Nodira Teacherova");
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");
            await bot.RegisterAsync(Outsider, "+998904000004", "Olim Outsiderov");

            // Admin promotes the teacher by phone number (national format, no country code)
            await bot.SendTextAsync(Admin, BotTexts.AssignTeacherButton);
            List<SentMessage> replies = await bot.SendTextAsync(Admin, "90 200 00 02");
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text.Contains("Nodira Teacherova"));

            SentMessage promotion = Assert.Single(replies, m => m.ChatId == Teacher);
            Assert.Equal(BotTexts.YouAreTeacherNow, promotion.Text);
            Assert.Contains(BotTexts.CreateExamButton, ButtonLabels(promotion));

            // Teacher creates a group
            await bot.SendTextAsync(Teacher, BotTexts.CreateGroupButton);
            replies = await bot.SendTextAsync(Teacher, "9-A matematika");
            string joinCode = SixDigitCode(Assert.Single(replies).Text);

            // Student joins it
            await bot.SendTextAsync(Student, BotTexts.JoinGroupButton);
            replies = await bot.SendTextAsync(Student, "000000");
            Assert.Equal(BotTexts.GroupNotFound, Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Student, joinCode);
            Assert.Contains(replies, m => m.ChatId == Student && m.Text == BotTexts.JoinedGroup("9-A matematika"));
            Assert.Contains(replies, m => m.ChatId == Teacher && m.Text.Contains("Sardor Studentov"));

            // Teacher creates an exam for the group
            await bot.SendTextAsync(Teacher, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Teacher, "Algebra 1-nazorat");

            replies = await bot.SendTextAsync(Teacher, "ab?");
            Assert.Contains("formati noto'g'ri", Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Teacher, "1a2b3c4d5a");
            SentMessage groupQuestion = Assert.Single(replies);
            Assert.Equal(BotTexts.AskExamGroup, groupQuestion.Text);
            List<InlineKeyboardButton> groupButtons = InlineButtons(groupQuestion);
            Assert.Equal(new[] { "9-A matematika", BotTexts.NoGroupButton }, groupButtons.Select(b => b.Text));

            replies = await bot.PressAsync(Teacher, groupButtons[0].CallbackData);
            SentMessage examCreated = Assert.Single(replies, m => m.ChatId == Teacher);
            Assert.Contains("Savollar soni: 5", examCreated.Text);
            Assert.Contains("0 / 1", examCreated.Text);
            string testKey = SixDigitCode(examCreated.Text);

            // Group students get a notice with a button, so they have no code to type
            SentMessage notification = Assert.Single(replies, m => m.ChatId == Student);
            Assert.Contains("Algebra 1-nazorat", notification.Text);
            Assert.Equal(BotTexts.SubmitAnswersButton, Assert.Single(InlineButtons(notification)).Text);
            Assert.DoesNotContain(replies, m => m.ChatId == Outsider);

            // Student submits answers: 4 of 5 correct
            await bot.SendTextAsync(Student, BotTexts.SubmitAnswersButton);
            replies = await bot.SendTextAsync(Student, "111111");
            Assert.Equal(BotTexts.ExamNotFound, Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Student, testKey);
            Assert.Contains("Algebra 1-nazorat", Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Student, "abc");
            Assert.Contains("5 ta savol", Assert.Single(replies).Text);

            replies = await bot.SubmitAnswersAsync(Student, "abcdb");
            Assert.Contains(replies, m => m.ChatId == Student && m.Text.Contains("4 / 5") && m.Text.Contains("80%"));
            Assert.Contains(replies, m => m.ChatId == Teacher && m.Text.Contains("Sardor Studentov") && m.Text.Contains("4/5"));

            // A second attempt is refused
            await bot.SendTextAsync(Student, BotTexts.SubmitAnswersButton);
            replies = await bot.SendTextAsync(Student, testKey);
            Assert.Contains("topshirib bo'lgansiz", Assert.Single(replies).Text);

            // Someone outside the group can still submit with the code; skipped questions are wrong
            await bot.SendTextAsync(Outsider, BotTexts.SubmitAnswersButton);
            await bot.SendTextAsync(Outsider, testKey);
            replies = await bot.SubmitAnswersAsync(Outsider, "1a 2b 3c");
            Assert.Contains(replies, m => m.ChatId == Outsider && m.Text.Contains("3 / 5") && m.Text.Contains("60%"));

            // Mistakes stay hidden while the exam is open
            replies = await bot.SendTextAsync(Student, BotTexts.MyResultsButton);
            Assert.Contains("test yopilgach", Assert.Single(replies).Text);
            Assert.DoesNotContain("Xato savollar", replies[0].Text);

            // Teacher opens the exam card, views the ranking, closes the exam
            replies = await bot.SendTextAsync(Teacher, BotTexts.MyExamsButton);
            InlineKeyboardButton examButton = Assert.Single(InlineButtons(Assert.Single(replies)));
            Assert.Contains("Algebra 1-nazorat", examButton.Text);

            replies = await bot.PressAsync(Teacher, examButton.CallbackData);
            SentMessage card = Assert.Single(replies);
            Assert.Contains("2 / 2", card.Text);
            Assert.Contains("70%", card.Text);
            List<InlineKeyboardButton> cardButtons = InlineButtons(card);
            Assert.Equal(BotTexts.ExamResultsButton, cardButtons.First().Text);
            Assert.Equal(BotTexts.CloseExamButton, cardButtons.Last().Text);

            // Another teacher's exam is not reachable by a student pressing the same button
            Assert.Empty(await bot.PressAsync(Student, examButton.CallbackData));

            replies = await bot.PressAsync(Teacher, cardButtons[0].CallbackData);
            string ranking = Assert.Single(replies).Text;
            Assert.Contains("1. Sardor Studentov — 4/5 (80%)", ranking);
            Assert.Contains("2. Olim Outsiderov — 3/5 (60%)", ranking);

            replies = await bot.PressAsync(Teacher, cardButtons.Last().CallbackData);
            Assert.Equal(BotTexts.ExamClosed, Assert.Single(replies).Text);

            replies = await bot.PressAsync(Teacher, cardButtons.Last().CallbackData);
            Assert.Equal(BotTexts.ExamAlreadyClosed, Assert.Single(replies).Text);

            // After closing: mistakes are shown, and the code no longer works
            replies = await bot.SendTextAsync(Student, BotTexts.MyResultsButton);
            Assert.Contains("Xato savollar: 5", Assert.Single(replies).Text);

            await bot.SendTextAsync(Outsider, BotTexts.SubmitAnswersButton);
            replies = await bot.SendTextAsync(Outsider, testKey);
            Assert.Equal(BotTexts.ExamNotFound, Assert.Single(replies).Text);

            // Admin statistics
            replies = await bot.SendTextAsync(Admin, BotTexts.StatisticsButton);
            Assert.Equal(BotTexts.Statistics(2, 1, 0, 1, 1, 2, 0), Assert.Single(replies).Text);
        }

        [Fact]
        public async Task ShouldCreateExamWithoutGroupWhenTeacherHasNoGroups()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);

            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Geometriya");
            List<SentMessage> replies = await bot.SendTextAsync(Admin, "abcd");

            SentMessage created = Assert.Single(replies);
            Assert.Contains("Test yaratildi", created.Text);
            Assert.Contains("guruhsiz", created.Text);
            Assert.Contains(BotTexts.CreateExamButton, ButtonLabels(created));
        }

        [Fact]
        public async Task ShouldCancelConversation()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");
            await bot.SendTextAsync(Student, BotTexts.SubmitAnswersButton);

            List<SentMessage> cancelReplies = await bot.SendTextAsync(Student, BotTexts.CancelButton);
            List<SentMessage> nextReplies = await bot.SendTextAsync(Student, "123456");

            Assert.Equal(BotTexts.Cancelled, Assert.Single(cancelReplies).Text);
            Assert.Equal(BotTexts.UnknownCommand, Assert.Single(nextReplies).Text);
        }

        private static string SixDigitCode(string text)
        {
            Match match = Regex.Match(text, @"\b\d{6}\b");
            Assert.True(match.Success, $"No 6-digit code in: {text}");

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
