// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Groups;
using ExamsBot.Models.GroupStudents;
using ExamsBot.Models.Payments;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Processings.Payments;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const string PeriodFormat = "yyyy-MM";
        private const int RecentPaymentCount = 5;

        // Admin: payments are only recorded here; the money is taken outside the bot.
        private async ValueTask ShowPaymentsMenuAsync(TelegramUser admin)
        {
            await SendAsync(admin, BotTexts.PaymentsMenu(BotClock.CurrentMonth()), InlineList(new[]
            {
                (BotTexts.AddPaymentButton, PaymentCallback(CallbackActions.PaymentAdd)),
                (BotTexts.DebtorsButton, PaymentCallback(CallbackActions.PaymentDebtors)),
                (BotTexts.MonthlyReportButton, PaymentCallback(CallbackActions.PaymentReport))
            }));
        }

        private async ValueTask HandlePaymentCallbackAsync(TelegramUser admin, string argument)
        {
            switch (argument)
            {
                case CallbackActions.PaymentAdd:
                    await ShowPaymentGroupsAsync(admin);
                    break;

                case CallbackActions.PaymentDebtors:
                    await ShowDebtorsAsync(admin);
                    break;

                case CallbackActions.PaymentReport:
                    await ShowMonthlyReportAsync(admin);
                    break;

                case CallbackActions.PaymentRemind:
                    await SendDebtRemindersAsync(admin);
                    break;

                case CallbackActions.PaymentCurrentMonth:
                    await SelectPaymentPeriodAsync(admin, BotClock.CurrentMonth());
                    break;

                case CallbackActions.PaymentPreviousMonth:
                    await SelectPaymentPeriodAsync(admin, BotClock.CurrentMonth().AddMonths(-1));
                    break;
            }
        }

        // Record a payment: 1) group, 2) student, 3) month, 4) amount
        private async ValueTask ShowPaymentGroupsAsync(TelegramUser admin)
        {
            List<Group> groups = await this.groupProcessingService.RetrieveAllActiveGroupsAsync();

            if (groups.Count == 0)
            {
                await SendAsync(admin, BotTexts.NoGroupsAtAll);

                return;
            }

            await SendAsync(admin, BotTexts.ChoosePaymentGroup, InlineList(groups.Select(group => (
                BotTexts.PaymentGroupLabel(group.Name, group.MonthlyFee),
                Callback(CallbackActions.PaymentGroup, group.GroupId)))));
        }

        private async ValueTask SelectPaymentGroupAsync(TelegramUser admin, Guid groupId)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            if (group is null)
            {
                await SendAsync(admin, BotTexts.NotFound);

                return;
            }

            List<TelegramUser> students = await RetrieveGroupStudentsAsync(groupId);

            if (students.Count == 0)
            {
                await SendAsync(admin, BotTexts.GroupHasNoStudents);

                return;
            }

            DateTime month = BotClock.CurrentMonth();

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByPeriodAsync(month);

            await SetConversationAsync(
                admin,
                ConversationState.PaymentChoosingStudent,
                data: groupId.ToString("N"));

            await SendAsync(
                admin,
                BotTexts.ChoosePaymentStudent(group.Name, month),
                InlineList(students.Select(student => (
                    BotTexts.PaymentStudentLabel(
                        student.FullName,
                        hasDebt: Debt(group, PaidAmount(payments, groupId, student.Id)) > 0),
                    Callback(CallbackActions.PaymentStudent, student.Id)))));
        }

        private async ValueTask SelectPaymentStudentAsync(TelegramUser admin, Guid studentId)
        {
            bool isChoosing = admin.ConversationState == ConversationState.PaymentChoosingStudent
                || admin.ConversationState == ConversationState.PaymentChoosingPeriod;

            string[] data = (admin.ConversationData ?? string.Empty).Split(DataSeparator);

            if (!isChoosing || !Guid.TryParseExact(data[0], "N", out Guid groupId))
            {
                await SendAsync(admin, BotTexts.PaymentSessionExpired);

                return;
            }

            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            TelegramUser student = (await RetrieveGroupStudentsAsync(groupId))
                .FirstOrDefault(member => member.Id == studentId);

            if (group is null || student is null)
            {
                await SendAsync(admin, BotTexts.NotFound);

                return;
            }

            DateTime month = BotClock.CurrentMonth();

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByPeriodAsync(month);

            decimal paid = PaidAmount(payments, groupId, studentId);

            await SetConversationAsync(
                admin,
                ConversationState.PaymentChoosingPeriod,
                data: $"{groupId:N}{DataSeparator}{studentId:N}");

            await SendAsync(
                admin,
                BotTexts.PaymentStudentCard(
                    studentName: student.FullName,
                    groupName: group.Name,
                    monthlyFee: group.MonthlyFee,
                    month: month,
                    paidAmount: paid,
                    debt: Debt(group, paid)),
                InlineList(new[]
                {
                    (BotTexts.PaymentPeriodButton(month),
                        PaymentCallback(CallbackActions.PaymentCurrentMonth)),

                    (BotTexts.PaymentPeriodButton(month.AddMonths(-1)),
                        PaymentCallback(CallbackActions.PaymentPreviousMonth))
                }));
        }

        private async ValueTask SelectPaymentPeriodAsync(TelegramUser admin, DateTime month)
        {
            string[] data = (admin.ConversationData ?? string.Empty).Split(DataSeparator);

            if (admin.ConversationState != ConversationState.PaymentChoosingPeriod || data.Length != 2)
            {
                await SendAsync(admin, BotTexts.PaymentSessionExpired);

                return;
            }

            string period = month.ToString(PeriodFormat, CultureInfo.InvariantCulture);

            await SetConversationAsync(
                admin,
                ConversationState.PaymentEnteringAmount,
                data: $"{data[0]}{DataSeparator}{data[1]}{DataSeparator}{period}");

            await SendAsync(admin, BotTexts.AskPaymentAmount(month), CancelKeyboard());
        }

        private async ValueTask ReceivePaymentAmountAsync(TelegramUser admin, string text)
        {
            if (!TryParseAmount(text, out decimal amount) || amount <= 0)
            {
                await SendAsync(admin, BotTexts.InvalidAmount);

                return;
            }

            string[] data = (admin.ConversationData ?? string.Empty).Split(DataSeparator);

            bool isValid = data.Length == 3
                & Guid.TryParseExact(data[0], "N", out Guid groupId)
                & Guid.TryParseExact(data.ElementAtOrDefault(1), "N", out Guid studentId)
                & DateTime.TryParseExact(
                    data.ElementAtOrDefault(2),
                    PeriodFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime month);

            Group group = isValid
                ? await this.groupProcessingService.RetrieveGroupByIdAsync(groupId)
                : null;

            TelegramUser student = isValid
                ? await this.telegramUserProcessingService.RetrieveTelegramUserByIdAsync(studentId)
                : null;

            await ResetConversationAsync(admin);

            if (group is null || student is null)
            {
                await SendMenuAsync(admin, BotTexts.PaymentSessionExpired);

                return;
            }

            await this.paymentProcessingService
                .AddPaymentAsync(student.Id, group.GroupId, amount, month, admin.Id);

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByPeriodAsync(month);

            decimal remainingDebt = Debt(group, PaidAmount(payments, group.GroupId, student.Id));

            await SendMenuAsync(admin, BotTexts.PaymentRecorded(
                studentName: student.FullName,
                groupName: group.Name,
                month: month,
                amount: amount,
                remainingDebt: remainingDebt));

            await TryNotifyAsync(student, BotTexts.PaymentReceivedNotification(
                groupName: group.Name,
                month: month,
                amount: amount,
                remainingDebt: remainingDebt));

            await NotifyParentsAsync(student.Id, BotTexts.ChildPaymentReceivedNotification(
                childName: student.FullName,
                groupName: group.Name,
                month: month,
                amount: amount,
                remainingDebt: remainingDebt));
        }

        // Admin: who still owes this month's fee
        private async ValueTask ShowDebtorsAsync(TelegramUser admin)
        {
            DateTime month = BotClock.CurrentMonth();
            List<PaymentLedgerRow> debtors = (await BuildLedgerAsync(month)).Where(row => row.Debt > 0).ToList();

            if (debtors.Count == 0)
            {
                await SendAsync(admin, BotTexts.NoDebtors(month));

                return;
            }

            List<string> sections = debtors
                .GroupBy(row => row.Group.GroupId)
                .Select(rows => BotTexts.DebtorGroupSection(
                    groupName: rows.First().Group.Name,
                    monthlyFee: rows.First().Group.MonthlyFee,
                    debtorLines: rows
                        .Select(row => BotTexts.DebtorLine(
                            row.Student.FullName,
                            row.Debt,
                            row.Student.PhoneNumber))
                        .ToList()))
                .ToList();

            List<string> messages = BotTexts.SplitIntoMessages(BotTexts.DebtorsTitle(month), sections);

            for (int index = 0; index < messages.Count; index++)
            {
                // The reminder button goes under the last part of the list
                bool isLast = index == messages.Count - 1;

                await SendAsync(admin, messages[index], isLast
                    ? InlineList(new[]
                    {
                        (BotTexts.SendRemindersButton, PaymentCallback(CallbackActions.PaymentRemind))
                    })
                    : null);
            }
        }

        private async ValueTask SendDebtRemindersAsync(TelegramUser admin)
        {
            DateTime month = BotClock.CurrentMonth();
            List<PaymentLedgerRow> debtors = (await BuildLedgerAsync(month)).Where(row => row.Debt > 0).ToList();

            foreach (PaymentLedgerRow row in debtors)
            {
                await TryNotifyAsync(
                    row.Student,
                    await WithPaymentDetailsAsync(BotTexts.DebtReminder(row.Group.Name, month, row.Debt)));

                await NotifyParentsAsync(row.Student.Id, await WithPaymentDetailsAsync(
                    BotTexts.ChildDebtReminder(
                        childName: row.Student.FullName,
                        groupName: row.Group.Name,
                        month: month,
                        debt: row.Debt)));
            }

            await SendAsync(admin, BotTexts.RemindersSent(debtors.Count));
        }

        // Admin: expected, collected and owed for this month, by group
        private async ValueTask ShowMonthlyReportAsync(TelegramUser admin)
        {
            DateTime month = BotClock.CurrentMonth();
            List<PaymentLedgerRow> ledger = await BuildLedgerAsync(month);

            if (ledger.Count == 0)
            {
                await SendAsync(admin, BotTexts.NoFeeGroups);

                return;
            }

            List<string> groupLines = ledger
                .GroupBy(row => row.Group.GroupId)
                .Select(rows => BotTexts.MonthlyReportGroupLine(
                    groupName: rows.First().Group.Name,
                    studentCount: rows.Count(),
                    expected: rows.Count() * rows.First().Group.MonthlyFee,
                    collected: rows.Sum(row => row.Paid),
                    debt: rows.Sum(row => row.Debt)))
                .ToList();

            string totals = BotTexts.MonthlyReportTotals(
                expected: ledger.Sum(row => row.Group.MonthlyFee),
                collected: ledger.Sum(row => row.Paid),
                debt: ledger.Sum(row => row.Debt));

            foreach (string message in BotTexts.SplitIntoMessages(
                BotTexts.MonthlyReportTitle(month),
                groupLines.Append(totals).ToList()))
            {
                await SendAsync(admin, message);
            }
        }

        // Admin: set a group's monthly fee (from the group card)
        private async ValueTask StartSettingGroupFeeAsync(TelegramUser admin, Guid groupId)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            if (group is null)
            {
                await SendAsync(admin, BotTexts.NotFound);

                return;
            }

            await SetConversationAsync(
                admin,
                ConversationState.SettingGroupFee,
                data: groupId.ToString("N"));

            await SendAsync(admin, BotTexts.AskGroupFee(group.Name), CancelKeyboard());
        }

        private async ValueTask ReceiveGroupFeeAsync(TelegramUser admin, string text)
        {
            // Zero is allowed: it means the group has no fee
            if (!TryParseAmount(text, out decimal monthlyFee))
            {
                await SendAsync(admin, BotTexts.InvalidAmount);

                return;
            }

            Group group = Guid.TryParseExact(admin.ConversationData, "N", out Guid groupId)
                ? await this.groupProcessingService.RetrieveGroupByIdAsync(groupId)
                : null;

            await ResetConversationAsync(admin);

            if (group is null)
            {
                await SendMenuAsync(admin, BotTexts.NotFound);

                return;
            }

            await this.groupProcessingService.SetMonthlyFeeAsync(group, monthlyFee);
            await SendMenuAsync(admin, BotTexts.GroupFeeSet(group.Name, monthlyFee));
        }

        // Student: own payment status and recent payments
        private async ValueTask ShowMyPaymentsAsync(TelegramUser student) =>
            await SendMenuAsync(student, await BuildPaymentSummaryAsync(student.Id));

        private async ValueTask<string> BuildPaymentSummaryAsync(Guid studentId)
        {
            DateTime month = BotClock.CurrentMonth();

            List<Group> groups = await this.groupProcessingService
                .RetrieveGroupsByStudentIdAsync(studentId);

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByStudentIdAsync(studentId);

            List<string> statusLines = groups
                .Where(group => group.MonthlyFee > 0)
                .Select(group => BotTexts.PaymentStatusLine(
                    groupName: group.Name,
                    paidAmount: payments
                        .Where(payment => payment.GroupId == group.GroupId && payment.PeriodMonth == month)
                        .Sum(payment => payment.Amount),
                    monthlyFee: group.MonthlyFee))
                .ToList();

            if (statusLines.Count == 0 && payments.Count == 0)
            {
                return BotTexts.NoPaymentInfo;
            }

            Dictionary<Guid, string> groupNamesById =
                groups.ToDictionary(group => group.GroupId, group => group.Name);

            List<string> historyLines = payments
                .Take(RecentPaymentCount)
                .Select(payment => BotTexts.PaymentHistoryLine(
                    paidOn: BotClock.TashkentDate(payment.CreatedAt),
                    amount: payment.Amount,
                    groupName: groupNamesById.GetValueOrDefault(payment.GroupId, "—"),
                    month: payment.PeriodMonth))
                .ToList();

            string summary = BotTexts.PaymentSummary(month, statusLines, historyLines);

            // "How to pay" is shown to those who have a fee to pay
            return statusLines.Count == 0 ? summary : await WithPaymentDetailsAsync(summary);
        }

        // One row per student of every active group that has a fee, for the given month.
        private async ValueTask<List<PaymentLedgerRow>> BuildLedgerAsync(DateTime month)
        {
            List<Group> groups = await this.groupProcessingService.RetrieveAllActiveGroupsAsync();
            List<GroupStudent> memberships = await this.groupProcessingService.RetrieveAllMembershipsAsync();

            Dictionary<Guid, TelegramUser> studentsById = await RetrieveUsersByIdAsync(
                memberships.Select(membership => membership.StudentId));

            List<Payment> payments = await this.paymentProcessingService
                .RetrievePaymentsByPeriodAsync(month);

            return PaymentLedger.Build(groups, memberships, studentsById, payments);
        }

        private static decimal PaidAmount(List<Payment> payments, Guid groupId, Guid studentId) =>
            PaymentLedger.PaidAmount(payments, groupId, studentId);

        private static decimal Debt(Group group, decimal paidAmount) =>
            PaymentLedger.Debt(group.MonthlyFee, paidAmount);

        private static bool TryParseAmount(string text, out decimal amount) =>
            PaymentAmount.TryParse(text, out amount);

        private static string PaymentCallback(string argument) =>
            $"{CallbackActions.Payment}:{argument}";
    }
}
