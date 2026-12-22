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
    public class CrmFlowTests
    {
        private const long Admin = 1001;
        private const long Teacher = 2002;
        private const long Sardor = 3003;
        private const long Sevara = 3004;
        private const long Parent = 5005;
        private const string GroupName = "9-A";

        [Fact]
        public async Task ShouldMarkAttendanceAndTellParentsOnce()
        {
            using var bot = new BotHarness(Admin);
            await SetUpCenterAsync(bot);
            string today = BotTexts.ShortDate(BotClock.TashkentToday());

            // Teacher opens today's sheet: everyone is present until marked otherwise
            List<SentMessage> replies = await bot.SendTextAsync(Teacher, BotTexts.AttendanceButton);
            InlineKeyboardButton groupButton = Assert.Single(InlineButtons(Assert.Single(replies)));
            Assert.Equal(GroupName, groupButton.Text);

            replies = await bot.PressAsync(Teacher, groupButton.CallbackData);
            SentMessage sheet = Assert.Single(replies);
            Assert.False(sheet.IsEdit);
            Assert.Contains($"{GroupName}, {today}", sheet.Text);
            Assert.Contains("Kelgan: 2 · ❌ Kelmagan: 0", sheet.Text);
            List<InlineKeyboardButton> rows = InlineButtons(sheet);

            Assert.Equal(
                new[] { "✅ Sardor Studentov", "✅ Sevara Studentova", BotTexts.SaveAttendanceButton },
                rows.Select(button => button.Text));

            // Tapping a student flips the mark in the same message
            replies = await bot.PressAsync(Teacher, rows[0].CallbackData);
            SentMessage edited = Assert.Single(replies);
            Assert.True(edited.IsEdit);
            Assert.Contains("Kelgan: 1 · ❌ Kelmagan: 1", edited.Text);
            Assert.Equal("❌ Sardor Studentov", InlineButtons(edited)[0].Text);

            replies = await bot.SendTextAsync(Teacher, "nimadir");
            Assert.Equal(BotTexts.UseButtonsAbove, Assert.Single(replies).Text);

            // Nothing is stored before saving
            replies = await bot.SendTextAsync(Sardor, BotTexts.MyAttendanceButton);
            Assert.Contains("hali davomat belgilanmagan", Assert.Single(replies).Text);

            // Saving turns the sheet into a summary and tells the absent child's parent
            replies = await bot.PressAsync(Teacher, rows[2].CallbackData);
            SentMessage summary = Assert.Single(replies, m => m.ChatId == Teacher);
            Assert.True(summary.IsEdit);
            Assert.Null(summary.ReplyMarkup);
            Assert.Contains("Davomat saqlandi", summary.Text);
            Assert.Contains("1. Sardor Studentov", summary.Text);

            SentMessage parentNotice = Assert.Single(replies, m => m.ChatId == Parent);
            Assert.Equal(BotTexts.ChildAbsentNotification("Sardor Studentov", GroupName, BotClock.TashkentToday()), parentNotice.Text);

            // The old sheet's buttons no longer work
            replies = await bot.PressAsync(Teacher, rows[2].CallbackData);
            Assert.Equal(BotTexts.AttendanceSheetExpired, Assert.Single(replies).Text);

            // Reopening continues from what was saved; saving again does not repeat the notice
            replies = await bot.PressAsync(Teacher, groupButton.CallbackData);
            rows = InlineButtons(Assert.Single(replies));
            Assert.Equal("❌ Sardor Studentov", rows[0].Text);

            replies = await bot.PressAsync(Teacher, rows[2].CallbackData);
            Assert.DoesNotContain(replies, m => m.ChatId == Parent);

            // Students see their own month
            replies = await bot.SendTextAsync(Sardor, BotTexts.MyAttendanceButton);
            Assert.Contains("Darslar: 1 · Qatnashgan: 0 (0%)", Assert.Single(replies).Text);
            Assert.Contains($"Kelmagan kunlar: {today}", replies[0].Text);

            replies = await bot.SendTextAsync(Sevara, BotTexts.MyAttendanceButton);
            Assert.Contains("Darslar: 1 · Qatnashgan: 1 (100%)", Assert.Single(replies).Text);

            // A student cannot mark attendance by pressing the same buttons
            Assert.Empty(await bot.PressAsync(Sardor, rows[1].CallbackData));
            Assert.Empty(await bot.PressAsync(Sardor, groupButton.CallbackData));

            // The parent sees it in the child view and in the weekly report
            replies = await bot.SendTextAsync(Parent, BotTexts.MyChildrenButton);
            replies = await bot.PressAsync(Parent, InlineButtons(replies.Single())[0].CallbackData);
            Assert.Contains($"Kelmagan kunlar: {today}", replies[1].Text);

            replies = await bot.SendWeeklyParentReportsAsync(DateTime.UtcNow.AddMinutes(5));
            Assert.Contains("👤 Sardor Studentov\n📅 Davomat: 0/1 dars", Assert.Single(replies).Text);
        }

        [Fact]
        public async Task ShouldRecordPaymentsAndTrackDebts()
        {
            using var bot = new BotHarness(Admin);
            await SetUpCenterAsync(bot);
            string month = BotTexts.MonthName(BotClock.CurrentMonth());

            // Payments belong to the admin only
            List<SentMessage> replies = await bot.SendTextAsync(Teacher, BotTexts.PaymentsButton);
            Assert.Equal(BotTexts.UnknownCommand, Assert.Single(replies).Text);
            Assert.Empty(await bot.PressAsync(Teacher, "p:add"));
            Assert.Empty(await bot.PressAsync(Teacher, "p:debt"));

            // Without a fee nobody owes anything
            replies = await OpenPaymentsAsync(bot, BotTexts.DebtorsButton);
            Assert.Equal(BotTexts.NoDebtors(BotClock.CurrentMonth()), Assert.Single(replies).Text);

            replies = await OpenPaymentsAsync(bot, BotTexts.MonthlyReportButton);
            Assert.Equal(BotTexts.NoFeeGroups, Assert.Single(replies).Text);

            // The admin sees the teacher's group and sets its monthly fee from the card
            replies = await bot.SendTextAsync(Admin, BotTexts.MyGroupsButton);
            replies = await bot.PressAsync(Admin, InlineButtons(Assert.Single(replies)).Single().CallbackData);
            SentMessage groupCard = Assert.Single(replies);
            Assert.Contains("Oylik to'lov: belgilanmagan", groupCard.Text);
            InlineKeyboardButton feeButton = Assert.Single(InlineButtons(groupCard));
            Assert.Equal(BotTexts.SetGroupFeeButton, feeButton.Text);

            // ...which the teacher cannot do
            replies = await bot.SendTextAsync(Teacher, BotTexts.MyGroupsButton);
            replies = await bot.PressAsync(Teacher, InlineButtons(Assert.Single(replies)).Single().CallbackData);
            Assert.Null(Assert.Single(replies).ReplyMarkup);
            Assert.Empty(await bot.PressAsync(Teacher, feeButton.CallbackData));

            await bot.PressAsync(Admin, feeButton.CallbackData);
            replies = await bot.SendTextAsync(Admin, "to'rt yuz ming");
            Assert.Equal(BotTexts.InvalidAmount, Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Admin, "400 000");
            Assert.Equal(BotTexts.GroupFeeSet(GroupName, 400000m), Assert.Single(replies).Text);
            Assert.Contains("400 000 so'm", replies[0].Text);

            // Now both students owe the fee
            replies = await OpenPaymentsAsync(bot, BotTexts.DebtorsButton);
            SentMessage debtors = Assert.Single(replies);
            Assert.Contains("1. Sardor Studentov — 400 000 so'm · 📞 +998903000003", debtors.Text);
            Assert.Contains("2. Sevara Studentova — 400 000 so'm", debtors.Text);
            InlineKeyboardButton remindButton = Assert.Single(InlineButtons(debtors));

            // A partial payment: the student and the parent are told, the debt goes down
            replies = await RecordPaymentAsync(bot, "Sardor Studentov", "150000");
            Assert.Contains(replies, m => m.ChatId == Admin
                && m.Text == BotTexts.PaymentRecorded("Sardor Studentov", GroupName, BotClock.CurrentMonth(), 150000m, 250000m));

            Assert.Contains(replies, m => m.ChatId == Sardor && m.Text.Contains("Qolgan qarz: 250 000 so'm"));
            Assert.Contains(replies, m => m.ChatId == Parent && m.Text.Contains("Sardor Studentov") && m.Text.Contains("150 000 so'm"));

            // The rest clears the debt
            replies = await RecordPaymentAsync(bot, "Sardor Studentov", "250.000");
            Assert.Contains(replies, m => m.ChatId == Sardor && m.Text.Contains("qarz yo'q"));

            replies = await OpenPaymentsAsync(bot, BotTexts.DebtorsButton);
            debtors = Assert.Single(replies);
            Assert.DoesNotContain("Sardor Studentov", debtors.Text);
            Assert.Contains("1. Sevara Studentova — 400 000 so'm", debtors.Text);

            // Reminders go only to those who still owe
            replies = await bot.PressAsync(Admin, remindButton.CallbackData);
            Assert.Contains(replies, m => m.ChatId == Admin && m.Text == BotTexts.RemindersSent(1));
            Assert.Contains(replies, m => m.ChatId == Sevara
                && m.Text == BotTexts.DebtReminder(GroupName, BotClock.CurrentMonth(), 400000m));

            Assert.DoesNotContain(replies, m => m.ChatId == Sardor || m.ChatId == Parent);

            // Monthly report
            replies = await OpenPaymentsAsync(bot, BotTexts.MonthlyReportButton);
            string report = Assert.Single(replies).Text;
            Assert.Contains($"Oylik hisobot — {month}", report);
            Assert.Contains("9-A (2 o'quvchi)\nKutilgan: 800 000 so'm\nTushgan: 400 000 so'm\nQarz: 400 000 so'm", report);

            // The student, and the parent in the child view, see the payment status
            replies = await bot.SendTextAsync(Sardor, BotTexts.MyPaymentsButton);
            string myPayments = Assert.Single(replies).Text;
            Assert.Contains("9-A: 400 000 so'm / 400 000 so'm — ✅ to'langan", myPayments);
            Assert.Equal(2, Regex.Matches(myPayments, "• ").Count);

            replies = await bot.SendTextAsync(Sevara, BotTexts.MyPaymentsButton);
            Assert.Contains("❗ qarz 400 000 so'm", Assert.Single(replies).Text);

            replies = await bot.SendTextAsync(Parent, BotTexts.MyChildrenButton);
            replies = await bot.PressAsync(Parent, InlineButtons(replies.Single())[0].CallbackData);
            Assert.Contains("✅ to'langan", replies[1].Text);
        }

        [Fact]
        public async Task ShouldRefuseStalePaymentButtons()
        {
            using var bot = new BotHarness(Admin);
            await SetUpCenterAsync(bot);

            // A month button pressed with no payment in progress
            List<SentMessage> replies = await bot.PressAsync(Admin, "p:cur");

            Assert.Equal(BotTexts.PaymentSessionExpired, Assert.Single(replies).Text);
        }

        [Theory]
        [InlineData(400000, "400 000 so'm")]
        [InlineData(0, "0 so'm")]
        [InlineData(1250000, "1 250 000 so'm")]
        [InlineData(999, "999 so'm")]
        public void ShouldFormatMoney(int amount, string expected)
        {
            Assert.Equal(expected, BotTexts.Money(amount));
        }

        // Admin, a teacher with one group, two students in it, and a parent of the first student.
        private static async Task SetUpCenterAsync(BotHarness bot)
        {
            await bot.RegisterAsync(Admin, "+998901000001", "Aziz Adminov", roleButton: null);
            await bot.RegisterAsync(Teacher, "+998902000002", "Nodira Teacherova");
            await bot.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");
            await bot.RegisterAsync(Sevara, "+998903000004", "Sevara Studentova");
            await bot.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);

            await bot.SendTextAsync(Admin, BotTexts.AssignTeacherButton);
            await bot.SendTextAsync(Admin, "+998902000002");

            await bot.SendTextAsync(Teacher, BotTexts.CreateGroupButton);
            string joinCode = Code((await bot.SendTextAsync(Teacher, GroupName)).Single().Text, 6);

            foreach (long student in new[] { Sardor, Sevara })
            {
                await bot.SendTextAsync(student, BotTexts.JoinGroupButton);
                await bot.SendTextAsync(student, joinCode);
            }

            string childCode = Code((await bot.SendTextAsync(Sardor, BotTexts.ParentCodeButton)).Single().Text, 8);
            await bot.SendTextAsync(Parent, BotTexts.AddChildButton);
            await bot.SendTextAsync(Parent, childCode);
        }

        // Opens the payments menu and presses one of its buttons
        private static async Task<List<SentMessage>> OpenPaymentsAsync(BotHarness bot, string buttonText)
        {
            List<SentMessage> menu = await bot.SendTextAsync(Admin, BotTexts.PaymentsButton);

            InlineKeyboardButton button = InlineButtons(Assert.Single(menu))
                .Single(candidate => candidate.Text == buttonText);

            return await bot.PressAsync(Admin, button.CallbackData);
        }

        // Walks the whole "add payment" conversation for the current month
        private static async Task<List<SentMessage>> RecordPaymentAsync(
            BotHarness bot,
            string studentName,
            string amount)
        {
            List<SentMessage> replies = await OpenPaymentsAsync(bot, BotTexts.AddPaymentButton);
            replies = await bot.PressAsync(Admin, InlineButtons(Assert.Single(replies)).Single().CallbackData);

            InlineKeyboardButton studentButton = InlineButtons(Assert.Single(replies))
                .Single(button => button.Text.EndsWith(studentName));

            replies = await bot.PressAsync(Admin, studentButton.CallbackData);
            List<InlineKeyboardButton> periods = InlineButtons(Assert.Single(replies));
            Assert.Equal(BotTexts.PaymentPeriodButton(BotClock.CurrentMonth()), periods[0].Text);

            await bot.PressAsync(Admin, periods[0].CallbackData);

            return await bot.SendTextAsync(Admin, amount);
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
