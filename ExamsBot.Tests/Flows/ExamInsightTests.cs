// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Services.Processings.Exams;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Flows
{
    public class ExamInsightTests
    {
        private const long Admin = 1001;
        private const long Sardor = 3003;
        private const long Sevara = 3004;
        private const long Olim = 3005;

        [Fact]
        public async Task ShouldShowWhoHasNotSubmittedAndRemindThem()
        {
            using var bot = new BotHarness(Admin);
            List<InlineKeyboardButton> card = await SetUpExamAsync(bot);

            Assert.Equal(
                new[]
                {
                    BotTexts.ExamResultsButton,
                    BotTexts.NonSubmittersButton,
                    BotTexts.QuestionAnalysisButton,
                    BotTexts.CommentResultButton,
                    BotTexts.ExamDeadlineButton,
                    BotTexts.CloseExamButton
                },
                card.Select(button => button.Text));

            // Only Olim has not answered
            List<SentMessage> replies = await bot.PressAsync(Admin, card[1].CallbackData);
            SentMessage pending = replies.Single();
            Assert.Contains("hali topshirmaganlar (1)", pending.Text);
            Assert.Contains("1. Olim Olimov", pending.Text);
            Assert.DoesNotContain("Sardor", pending.Text);
            InlineKeyboardButton remindButton = InlineButtons(pending).Single();
            Assert.Equal(BotTexts.RemindNonSubmittersButton, remindButton.Text);

            // The reminder goes to him alone, with a button that starts the submission
            replies = await bot.PressAsync(Admin, remindButton.CallbackData);
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.ExamRemindersSent(1));
            SentMessage reminder = replies.Single(m => m.ChatId == Olim);
            Assert.Equal(BotTexts.ExamReminder("Algebra", 5), reminder.Text);
            Assert.DoesNotContain(replies, m => m.ChatId == Sardor || m.ChatId == Sevara);

            replies = await bot.PressAsync(Olim, InlineButtons(reminder).Single().CallbackData);
            Assert.Equal(BotTexts.AskAnswers("Algebra", 5), replies.Single().Text);

            // Students cannot use the teacher's buttons
            Assert.Empty(await bot.PressAsync(Sardor, card[1].CallbackData));
            Assert.Empty(await bot.PressAsync(Sardor, remindButton.CallbackData));

            // Once everybody has answered there is nobody to list
            await bot.SubmitAnswersAsync(Olim, "abcda");
            replies = await bot.PressAsync(Admin, card[1].CallbackData);
            Assert.Equal(BotTexts.NobodyIsPending, replies.Single().Text);
        }

        [Fact]
        public async Task ShouldNotOfferRemindersForClosedExam()
        {
            using var bot = new BotHarness(Admin);
            List<InlineKeyboardButton> card = await SetUpExamAsync(bot);
            List<SentMessage> replies = await bot.PressAsync(Admin, card[1].CallbackData);
            InlineKeyboardButton remindButton = InlineButtons(replies.Single()).Single();

            await bot.PressAsync(Admin, card.Last().CallbackData);

            // The list is still there, but without the reminder button
            replies = await bot.PressAsync(Admin, card[1].CallbackData);
            Assert.Contains("1. Olim Olimov", replies.Single().Text);
            Assert.Null(replies.Single().ReplyMarkup);

            // ...and the old button no longer sends anything
            replies = await bot.PressAsync(Admin, remindButton.CallbackData);
            Assert.Equal(BotTexts.ExamAlreadyClosed, replies.Single().Text);
        }

        [Fact]
        public async Task ShouldShowQuestionAnalysisHardestFirst()
        {
            using var bot = new BotHarness(Admin);
            List<InlineKeyboardButton> card = await SetUpExamAsync(bot);

            List<SentMessage> replies = await bot.PressAsync(Admin, card[2].CallbackData);
            string[] lines = replies.Single().Text.Split('\n');

            Assert.Contains("savollar tahlili", lines[0]);
            Assert.Contains("Topshirganlar: 2", lines[1]);

            // Key "abcda"; Sardor answered "abcdb", Sevara "abcab"
            Assert.Equal(
                new[]
                {
                    "5-savol: 0% to'g'ri (0/2) · javob a · ko'p xato: b",
                    "4-savol: 50% to'g'ri (1/2) · javob d · ko'p xato: a",
                    "1-savol: 100% to'g'ri (2/2) · javob a",
                    "2-savol: 100% to'g'ri (2/2) · javob b",
                    "3-savol: 100% to'g'ri (2/2) · javob c"
                },
                lines.Where(line => line.Contains("-savol:")));
        }

        [Fact]
        public async Task ShouldSayWhenThereIsNothingToAnalyze()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Geometriya");
            await bot.SendTextAsync(Admin, "abcd");

            List<SentMessage> replies = await bot.SendTextAsync(Admin, BotTexts.MyExamsButton);
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);
            List<InlineKeyboardButton> card = InlineButtons(replies.Single());

            // Nobody was assigned (no group) and nobody answered
            Assert.Equal(BotTexts.NobodyIsPending, (await bot.PressAsync(Admin, card[1].CallbackData)).Single().Text);
            Assert.Equal(BotTexts.NoResultsYet, (await bot.PressAsync(Admin, card[2].CallbackData)).Single().Text);
        }

        [Fact]
        public void ShouldCountUnansweredAsWrongButNotAsACommonMistake()
        {
            List<QuestionStat> stats = AnswerSheet.AnalyzeQuestions(
                answerKey: "ab",
                studentAnswerSheets: new[] { "a-", "c-", "cb", "d" });

            Assert.Equal(1, stats[0].CorrectCount);
            Assert.Equal('c', stats[0].MostCommonWrongAnswer);

            // Three of four left question 2 blank (one sheet is even too short): no wrong letter stands out
            Assert.Equal(1, stats[1].CorrectCount);
            Assert.Null(stats[1].MostCommonWrongAnswer);
        }

        // A group of three with an exam (key "abcda"); Sardor and Sevara have answered, Olim has not.
        // Returns the buttons of the exam's card.
        private static async Task<List<InlineKeyboardButton>> SetUpExamAsync(BotHarness bot)
        {
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");
            await bot.RegisterAsync(Sevara, "+998903000004", "Sevara Studentova");
            await bot.RegisterAsync(Olim, "+998903000005", "Olim Olimov");

            await bot.SendTextAsync(Admin, BotTexts.CreateGroupButton);
            string joinCode = Regex.Match((await bot.SendTextAsync(Admin, "9-A")).Single().Text, @"\b\d{6}\b").Value;

            foreach (long student in new[] { Sardor, Sevara, Olim })
            {
                await bot.SendTextAsync(student, "/start g_" + joinCode);
            }

            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Algebra");
            List<SentMessage> replies = await bot.SendTextAsync(Admin, "abcda");
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);

            foreach ((long student, string answers) in new[] { (Sardor, "abcdb"), (Sevara, "abcab") })
            {
                SentMessage notice = replies.Single(m => m.ChatId == student);
                await bot.PressAsync(student, InlineButtons(notice).Single().CallbackData);
                await bot.SubmitAnswersAsync(student, answers);
            }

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
