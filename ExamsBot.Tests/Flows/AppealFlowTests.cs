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
    public class AppealFlowTests
    {
        private const long Admin = 1001;
        private const long Teacher = 2002;
        private const long OtherTeacher = 2003;
        private const long Student = 3003;
        private const long Parent = 5005;

        [Fact]
        public async Task ShouldSendAppealToAdministrationAndDeliverAnswer()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");

            // A student with no teachers writes straight to the administration
            List<SentMessage> replies = await bot.SendTextAsync(Student, BotTexts.WriteAppealButton);
            Assert.Equal(BotTexts.AskAppealText(BotTexts.Administration), Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Student, new string('x', 2001));
            Assert.Equal(BotTexts.AppealTextTooLong, Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Student, "Dars jadvali qachon o'zgaradi?");
            Assert.Contains(replies, m => m.ChatId == Student
                && m.Text == BotTexts.AppealCreated(1, BotTexts.Administration));

            SentMessage notification = Assert.Single(replies, m => m.ChatId == Admin);
            Assert.Contains("Murojaat №1", notification.Text);
            Assert.Contains("Sardor Studentov (o'quvchi)", notification.Text);
            Assert.Contains("+998903000003", notification.Text);
            Assert.Contains("Dars jadvali qachon o'zgaradi?", notification.Text);
            List<InlineKeyboardButton> actions = InlineButtons(notification);
            Assert.Equal(new[] { BotTexts.AnswerAppealButton, BotTexts.CloseAppealButton }, actions.Select(b => b.Text));

            replies = await bot.SendTextAsync(Student, BotTexts.MyAppealsButton);
            Assert.Contains("№1", Assert.Single(replies).Text);
            Assert.Contains("Javob kutilmoqda", replies[0].Text);

            replies = await bot.SendTextAsync(Admin, BotTexts.StatisticsButton);
            Assert.Equal(BotTexts.Statistics(1, 0, 0, 0, 0, 0, 1), Assert.Single(replies).Text);

            // The admin answers from the notification button
            replies = await bot.PressAsync(Admin, actions[0].CallbackData);
            Assert.Equal(BotTexts.AskAppealAnswer(1), Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Admin, "Dushanbadan boshlab.");
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.AppealAnswered(1));

            SentMessage answer = Assert.Single(replies, m => m.ChatId == Student);
            Assert.Contains("Dushanbadan boshlab.", answer.Text);
            Assert.Contains("Aziz Adminov", answer.Text);

            // It cannot be answered or closed twice
            replies = await bot.PressAsync(Admin, actions[0].CallbackData);
            Assert.Equal(BotTexts.AppealAlreadyHandled(1), Assert.Single(replies).Text);

            replies = await bot.PressAsync(Admin, actions[1].CallbackData);
            Assert.Equal(BotTexts.AppealAlreadyHandled(1), Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Student, BotTexts.MyAppealsButton);
            Assert.Contains("Javob berilgan", Assert.Single(replies).Text);
            Assert.Contains("Dushanbadan boshlab.", replies[0].Text);

            replies = await bot.SendTextAsync(Admin, BotTexts.AppealsInboxButton);
            Assert.Equal(BotTexts.NoOpenAppeals, Assert.Single(replies).Text);
        }

        [Fact]
        public async Task ShouldSendParentAppealOnlyToChosenTeacher()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Teacher, "+998902000002", "Nodira Teacherova");
            await bot.RegisterAsync(OtherTeacher, "+998902000003", "Olim Boshqayev");
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");
            await bot.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);
            await PromoteToTeacherAsync(bot, "+998902000002");
            await PromoteToTeacherAsync(bot, "+998902000003");

            // The parent's child studies in Teacher's group
            string childCode = Code((await bot.SendTextAsync(Student, BotTexts.ParentCodeButton)).Single().Text, 8);
            await bot.SendTextAsync(Parent, BotTexts.AddChildButton);
            await bot.SendTextAsync(Parent, childCode);

            await bot.SendTextAsync(Teacher, BotTexts.CreateGroupButton);
            string joinCode = Code((await bot.SendTextAsync(Teacher, "9-A")).Single().Text, 6);
            await bot.SendTextAsync(Student, BotTexts.JoinGroupButton);
            await bot.SendTextAsync(Student, joinCode);

            // The parent may choose the administration or the child's teacher, nobody else
            List<SentMessage> replies = await bot.SendTextAsync(Parent, BotTexts.WriteAppealButton);
            SentMessage recipientQuestion = Assert.Single(replies);
            Assert.Equal(BotTexts.ChooseAppealRecipient, recipientQuestion.Text);
            List<InlineKeyboardButton> recipients = InlineButtons(recipientQuestion);

            Assert.Equal(
                new[] { BotTexts.AdministrationButton, "👩‍🏫 Nodira Teacherova" },
                recipients.Select(b => b.Text));

            replies = await bot.PressAsync(Parent, recipients[1].CallbackData);
            Assert.Equal(BotTexts.AskAppealText("Nodira Teacherova"), Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Parent, "Farzandim qaysi mavzularda qiynalyapti?");
            Assert.Contains(replies, m => m.ChatId == Parent
                && m.Text == BotTexts.AppealCreated(1, "Nodira Teacherova"));

            SentMessage notification = Assert.Single(replies, m => m.ChatId == Teacher);
            Assert.Contains("Dilnoza Parentova (ota-ona)", notification.Text);
            Assert.DoesNotContain(replies, m => m.ChatId == Admin || m.ChatId == OtherTeacher);
            List<InlineKeyboardButton> actions = InlineButtons(notification);

            // Another teacher neither sees nor can handle it
            replies = await bot.SendTextAsync(OtherTeacher, BotTexts.AppealsInboxButton);
            Assert.Equal(BotTexts.NoOpenAppeals, Assert.Single(replies).Text);

            replies = await bot.PressAsync(OtherTeacher, actions[0].CallbackData);
            Assert.Equal(BotTexts.NotFound, Assert.Single(replies).Text);

            // Students and parents cannot use staff buttons at all
            Assert.Empty(await bot.PressAsync(Student, actions[0].CallbackData));
            Assert.Empty(await bot.PressAsync(Parent, actions[1].CallbackData));

            // A recipient id that is not one of the author's teachers is refused
            string forgedRecipient =
                recipients[1].CallbackData.Split(':')[0] + ":" + System.Guid.NewGuid().ToString("N");

            replies = await bot.PressAsync(Student, forgedRecipient);
            Assert.Equal(BotTexts.NotFound, Assert.Single(replies).Text);

            // The admin sees every open appeal for oversight
            replies = await OpenInboxAsAdminAsync(bot);
            InlineKeyboardButton listed = Assert.Single(InlineButtons(Assert.Single(replies)));
            Assert.Equal(BotTexts.AppealListLabel(1, "Dilnoza Parentova"), listed.Text);

            // The teacher opens it from the inbox and closes it without an answer
            replies = await bot.SendTextAsync(Teacher, BotTexts.AppealsInboxButton);
            listed = Assert.Single(InlineButtons(Assert.Single(replies)));

            replies = await bot.PressAsync(Teacher, listed.CallbackData);
            SentMessage card = Assert.Single(replies);
            Assert.Contains("Farzandim qaysi mavzularda qiynalyapti?", card.Text);
            InlineKeyboardButton closeButton = InlineButtons(card)
                .Single(button => button.Text == BotTexts.CloseAppealButton);

            replies = await bot.PressAsync(Teacher, closeButton.CallbackData);
            Assert.Contains(replies, m => m.ChatId == Teacher && m.Text == BotTexts.AppealClosed(1));
            Assert.Contains(replies, m => m.ChatId == Parent && m.Text == BotTexts.AppealClosedNotification(1));

            replies = await bot.SendTextAsync(Teacher, BotTexts.AppealsInboxButton);
            Assert.Equal(BotTexts.NoOpenAppeals, Assert.Single(replies).Text);
        }

        [Fact]
        public async Task ShouldNumberAppealsInOrderAndListOldestFirst()
        {
            using var bot = new BotHarness(Admin);
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Student, "+998903000003", "Sardor Studentov");

            foreach (string text in new[] { "Birinchi", "Ikkinchi" })
            {
                await bot.SendTextAsync(Student, BotTexts.WriteAppealButton);
                await bot.SendTextAsync(Student, text);
            }

            List<SentMessage> inbox = await bot.SendTextAsync(Admin, BotTexts.AppealsInboxButton);
            List<SentMessage> mine = await bot.SendTextAsync(Student, BotTexts.MyAppealsButton);

            Assert.Equal(
                new[]
                {
                    BotTexts.AppealListLabel(1, "Sardor Studentov"),
                    BotTexts.AppealListLabel(2, "Sardor Studentov")
                },
                InlineButtons(Assert.Single(inbox)).Select(b => b.Text));

            // The author sees the newest first
            string myAppeals = Assert.Single(mine).Text;
            Assert.True(myAppeals.IndexOf("Ikkinchi") < myAppeals.IndexOf("Birinchi"));
        }

        [Fact]
        public void ShouldSplitLongListsIntoSeveralMessages()
        {
            List<string> lines = Enumerable.Repeat(new string('a', 1500), 5).ToList();

            List<string> messages = BotTexts.SplitIntoMessages("Sarlavha", lines);

            Assert.Equal(3, messages.Count);
            Assert.All(messages, message => Assert.True(message.Length <= 4096));
            Assert.StartsWith("Sarlavha", messages[0]);
            Assert.Equal(5, messages.Sum(message => Regex.Matches(message, "a{1500}").Count));
        }

        private static Task<List<SentMessage>> OpenInboxAsAdminAsync(BotHarness bot) =>
            bot.SendTextAsync(Admin, BotTexts.AppealsInboxButton);

        private static async Task PromoteToTeacherAsync(BotHarness bot, string phoneNumber)
        {
            await bot.SendTextAsync(Admin, BotTexts.AssignTeacherButton);
            await bot.SendTextAsync(Admin, phoneNumber);
        }

        private static string Code(string text, int digits)
        {
            Match match = Regex.Match(text, $@"\b\d{{{digits}}}\b");
            Assert.True(match.Success, $"No {digits}-digit code in: {text}");

            return match.Value;
        }

        private static List<InlineKeyboardButton> InlineButtons(SentMessage message)
        {
            var keyboard = Assert.IsType<InlineKeyboardMarkup>(message.ReplyMarkup);

            return keyboard.InlineKeyboard.SelectMany(row => row).ToList();
        }
    }
}
