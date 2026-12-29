// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Services.Orchestrations.Telegrams;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Flows
{
    public class TeacherToolsTests
    {
        private const long Admin = 1001;
        private const long Sardor = 3003;
        private const long Olim = 3005;
        private const long Parent = 5005;

        [Fact]
        public async Task ShouldCloseExamWhenItsDeadlinePasses()
        {
            using var bot = new BotHarness(Admin);
            await SetUpGroupAsync(bot, "9-A", Sardor, Olim);
            await LinkParentAsync(bot, child: Olim);
            (List<InlineKeyboardButton> card, string testKey) = await CreateExamAsync(bot, answeredBy: Sardor);

            // The teacher picks a deadline from ready-made choices
            InlineKeyboardButton deadlineButton = card.Single(b => b.Text == BotTexts.ExamDeadlineButton);
            List<SentMessage> replies = await bot.PressAsync(Admin, deadlineButton.CallbackData);
            List<InlineKeyboardButton> options = InlineButtons(replies.Single());
            Assert.Equal(BotTexts.DeadlineInOneHour, options.First().Text);
            Assert.Equal(BotTexts.NoDeadline, options.Last().Text);

            // Only the student who still has to answer is told
            replies = await bot.PressAsync(Admin, options.First().CallbackData);
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text.Contains("testining muddati"));
            SentMessage notice = replies.Single(m => m.ChatId == Olim);
            Assert.Contains("gacha topshirish kerak", notice.Text);
            Assert.Equal(BotTexts.SubmitAnswersButton, InlineButtons(notice).Single().Text);
            Assert.DoesNotContain(replies, m => m.ChatId == Sardor);

            replies = await bot.SendTextAsync(Admin, BotTexts.MyExamsButton);
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);
            Assert.Contains("⏰ Muddat:", replies.Single().Text);

            // Before the deadline nothing happens
            Assert.Empty(await bot.CloseExpiredExamsAsync(DateTime.UtcNow.AddMinutes(30)));

            // After it the exam is closed by itself: the teacher and the parents hear about it
            replies = await bot.CloseExpiredExamsAsync(DateTime.UtcNow.AddHours(2));
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.ExamClosedByDeadline("Algebra", 1));
            Assert.Contains(replies, m => m.ChatId == Parent && m.Text == BotTexts.ChildMissedExam("Olim Olimov", "Algebra"));

            // Once: the next check finds nothing to close
            Assert.Empty(await bot.CloseExpiredExamsAsync(DateTime.UtcNow.AddHours(3)));

            await bot.SendTextAsync(Olim, BotTexts.SubmitAnswersButton);
            Assert.Equal(BotTexts.ExamNotFound, (await bot.SendTextAsync(Olim, testKey)).Single().Text);
        }

        [Fact]
        public async Task ShouldRemoveDeadline()
        {
            using var bot = new BotHarness(Admin);
            await SetUpGroupAsync(bot, "9-A", Sardor);
            (List<InlineKeyboardButton> card, string _) = await CreateExamAsync(bot, answeredBy: null);
            InlineKeyboardButton deadlineButton = card.Single(b => b.Text == BotTexts.ExamDeadlineButton);

            List<SentMessage> replies = await bot.PressAsync(Admin, deadlineButton.CallbackData);
            List<InlineKeyboardButton> options = InlineButtons(replies.Single());
            await bot.PressAsync(Admin, options.First().CallbackData);
            replies = await bot.PressAsync(Admin, options.Last().CallbackData);

            // Nobody but the teacher is told, and the exam no longer expires
            Assert.Equal(BotTexts.ExamDeadlineSet("Algebra", deadlineUtc: null), replies.Single().Text);
            Assert.Empty(await bot.CloseExpiredExamsAsync(DateTime.UtcNow.AddDays(30)));

            // Students cannot set deadlines
            Assert.Empty(await bot.PressAsync(Sardor, options.First().CallbackData));
        }

        [Fact]
        public async Task ShouldSendAnnouncementToGroupStudentsAndTheirParents()
        {
            using var bot = new BotHarness(Admin);
            await SetUpGroupAsync(bot, "9-A", Sardor);
            await SetUpGroupAsync(bot, "9-B", Olim);
            await LinkParentAsync(bot, child: Sardor);

            Assert.Contains(BotTexts.AnnouncementButton, ButtonLabels((await bot.SendTextAsync(Admin, BotTexts.MoreButton)).Single()));

            List<SentMessage> replies = await bot.SendTextAsync(Admin, BotTexts.AnnouncementButton);
            List<InlineKeyboardButton> groups = InlineButtons(replies.Single());
            Assert.Equal(new[] { "9-A", "9-B", BotTexts.AllGroupsButton }, groups.Select(b => b.Text));

            // One group: its student and the student's parent, nobody else
            replies = await bot.PressAsync(Admin, groups[0].CallbackData);
            Assert.Equal(BotTexts.AskAnnouncementText("9-A"), replies.Single().Text);

            replies = await bot.SendTextAsync(Admin, "Ertaga dars 15:00 da.");
            string announcement = BotTexts.Announcement("9-A", "Ertaga dars 15:00 da.", "Aziz Adminov");
            Assert.Contains(replies, m => m.ChatId == Sardor && m.Text == announcement);
            Assert.Contains(replies, m => m.ChatId == Parent && m.Text == announcement);
            Assert.DoesNotContain(replies, m => m.ChatId == Olim);
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.AnnouncementSent(2));

            // All groups: everyone once
            await bot.SendTextAsync(Admin, BotTexts.AnnouncementButton);
            await bot.PressAsync(Admin, groups[2].CallbackData);
            replies = await bot.SendTextAsync(Admin, "Bayram bilan!");
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.AnnouncementSent(3));
            Assert.Equal(3, replies.Count(m => m.ChatId != Admin));

            // Students cannot announce, by menu or by button
            Assert.Equal(BotTexts.UnknownCommand, (await bot.SendTextAsync(Sardor, BotTexts.AnnouncementButton)).Single().Text);
            Assert.Empty(await bot.PressAsync(Sardor, groups[0].CallbackData));
        }

        [Fact]
        public async Task ShouldRenameGroupAndRemoveStudent()
        {
            using var bot = new BotHarness(Admin);
            await SetUpGroupAsync(bot, "9-A", Sardor, Olim);

            List<SentMessage> replies = await bot.SendTextAsync(Admin, BotTexts.MyGroupsButton);
            string groupCallback = InlineButtons(replies.Single())[0].CallbackData;
            List<InlineKeyboardButton> card = InlineButtons((await bot.PressAsync(Admin, groupCallback)).Single());
            InlineKeyboardButton renameButton = card.Single(b => b.Text == BotTexts.RenameGroupButton);
            InlineKeyboardButton removeButton = card.Single(b => b.Text == BotTexts.RemoveStudentButton);

            // Rename
            replies = await bot.PressAsync(Admin, renameButton.CallbackData);
            Assert.Equal(BotTexts.AskNewGroupName("9-A"), replies.Single().Text);
            replies = await bot.SendTextAsync(Admin, "9-A algebra");
            Assert.Equal(BotTexts.GroupRenamed("9-A", "9-A algebra"), replies.Single().Text);

            // Remove a student: pick from the list
            replies = await bot.PressAsync(Admin, removeButton.CallbackData);
            List<InlineKeyboardButton> students = InlineButtons(replies.Single());
            Assert.Equal(new[] { "Olim Olimov", "Sardor Studentov" }, students.Select(b => b.Text));

            replies = await bot.PressAsync(Admin, students[0].CallbackData);
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.StudentRemovedFromGroup("Olim Olimov", "9-A algebra"));
            Assert.Contains(replies, m => m.ChatId == Olim && m.Text == BotTexts.YouWereRemovedFromGroup("9-A algebra"));

            string groupCard = (await bot.PressAsync(Admin, groupCallback)).Single().Text;
            Assert.Contains("O'quvchilar soni: 1", groupCard);
            Assert.DoesNotContain("Olim Olimov", groupCard);

            // The used list cannot remove anyone else
            replies = await bot.PressAsync(Admin, students[1].CallbackData);
            Assert.Equal(BotTexts.RemovalListExpired, replies.Single().Text);

            // Students cannot manage groups
            Assert.Empty(await bot.PressAsync(Sardor, renameButton.CallbackData));
            Assert.Empty(await bot.PressAsync(Sardor, removeButton.CallbackData));
        }

        [Fact]
        public async Task ShouldMarkYesterdaysAttendance()
        {
            using var bot = new BotHarness(Admin);
            await SetUpGroupAsync(bot, "9-A", Sardor);
            await LinkParentAsync(bot, child: Sardor);
            DateTime yesterday = BotClock.TashkentToday().AddDays(-1);

            List<SentMessage> replies = await bot.SendTextAsync(Admin, BotTexts.AttendanceButton);
            InlineKeyboardButton yesterdayButton = InlineButtons(replies.Single()).Last();
            Assert.Equal(BotTexts.YesterdayLessonButton, yesterdayButton.Text);

            replies = await bot.PressAsync(Admin, yesterdayButton.CallbackData);
            Assert.Equal(BotTexts.ChooseYesterdayAttendanceGroup, replies.Single().Text);

            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);
            Assert.Contains(BotTexts.ShortDate(yesterday), replies.Single().Text);
            List<InlineKeyboardButton> sheet = InlineButtons(replies.Single());

            await bot.PressAsync(Admin, sheet[0].CallbackData);
            replies = await bot.PressAsync(Admin, sheet.Last().CallbackData);

            // The parent's notice names the day instead of saying "today"
            SentMessage notice = replies.Single(m => m.ChatId == Parent);
            Assert.Equal(BotTexts.ChildAbsentNotification("Sardor Studentov", "9-A", yesterday), notice.Text);
            Assert.DoesNotContain("bugun", notice.Text);

            // Today's sheet is separate and untouched
            replies = await bot.SendTextAsync(Admin, BotTexts.AttendanceButton);
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);
            Assert.Contains("Kelmagan: 0", replies.Single().Text);
        }

        // The admin leads the group; the students join by its link.
        private static async Task SetUpGroupAsync(BotHarness bot, string groupName, params long[] students)
        {
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.SendTextAsync(Admin, BotTexts.CreateGroupButton);
            string joinCode = Regex.Match((await bot.SendTextAsync(Admin, groupName)).Single().Text, @"\b\d{6}\b").Value;

            foreach (long student in students)
            {
                await bot.RegisterAsync(student, $"+99890{student}", student == Sardor ? "Sardor Studentov" : "Olim Olimov");
                await bot.SendTextAsync(student, "/start g_" + joinCode);
            }
        }

        private static async Task LinkParentAsync(BotHarness bot, long child)
        {
            string code = Regex.Match((await bot.SendTextAsync(child, BotTexts.ParentCodeButton)).Single().Text, @"\b\d{8}\b").Value;
            await bot.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);
            await bot.SendTextAsync(Parent, "/start p_" + code);
        }

        // Creates "Algebra" (key "abcda") for the admin's first group. Returns the card's buttons and the test code.
        private static async Task<(List<InlineKeyboardButton> Card, string TestKey)> CreateExamAsync(
            BotHarness bot,
            long? answeredBy)
        {
            await bot.SendTextAsync(Admin, BotTexts.CreateExamButton);
            await bot.SendTextAsync(Admin, "Algebra");
            List<SentMessage> replies = await bot.SendTextAsync(Admin, "abcda");
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);
            string testKey = Regex.Match(replies.Single(m => m.ChatId == Admin).Text, @"\b\d{6}\b").Value;

            if (answeredBy is not null)
            {
                SentMessage notice = replies.Single(m => m.ChatId == answeredBy);
                await bot.PressAsync(answeredBy.Value, InlineButtons(notice).Single().CallbackData);
                await bot.SubmitAnswersAsync(answeredBy.Value, "abcda");
            }

            replies = await bot.SendTextAsync(Admin, BotTexts.MyExamsButton);
            replies = await bot.PressAsync(Admin, InlineButtons(replies.Single())[0].CallbackData);

            return (InlineButtons(replies.Single()), testKey);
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
