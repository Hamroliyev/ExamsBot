// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using ExamsBot.Models.Groups;
using ExamsBot.Models.GroupStudents;
using ExamsBot.Models.Payments;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Processings.Payments
{
    /// <summary>
    /// Works out who paid what and who still owes, from one month's payments.
    /// </summary>
    public static class PaymentLedger
    {
        // One row per student of every group that has a fee. The payments must all be of one month.
        public static List<PaymentLedgerRow> Build(
            IEnumerable<Group> groups,
            IEnumerable<GroupStudent> memberships,
            IReadOnlyDictionary<Guid, TelegramUser> studentsById,
            IReadOnlyCollection<Payment> payments)
        {
            Dictionary<Guid, Group> feeGroupsById = groups
                .Where(group => group.MonthlyFee > 0)
                .ToDictionary(group => group.GroupId);

            var ledger = new List<PaymentLedgerRow>();

            foreach (GroupStudent membership in memberships)
            {
                if (!feeGroupsById.TryGetValue(membership.GroupId, out Group group) ||
                    !studentsById.TryGetValue(membership.StudentId, out TelegramUser student))
                {
                    continue;
                }

                decimal paid = PaidAmount(payments, group.GroupId, student.Id);

                ledger.Add(new PaymentLedgerRow
                {
                    Group = group,
                    Student = student,
                    Paid = paid,
                    Debt = Debt(group.MonthlyFee, paid)
                });
            }

            return ledger
                .OrderBy(row => row.Group.Name)
                .ThenBy(row => row.Student.FullName)
                .ToList();
        }

        public static decimal PaidAmount(
            IEnumerable<Payment> payments,
            Guid groupId,
            Guid studentId)
        {
            return payments
                .Where(payment => payment.GroupId == groupId && payment.StudentId == studentId)
                .Sum(payment => payment.Amount);
        }

        // Overpaying never produces a negative debt
        public static decimal Debt(decimal monthlyFee, decimal paidAmount) =>
            Math.Max(0, monthlyFee - paidAmount);
    }
}
