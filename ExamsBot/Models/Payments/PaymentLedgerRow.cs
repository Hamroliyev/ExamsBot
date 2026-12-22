// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using ExamsBot.Models.Groups;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Models.Payments
{
    /// <summary>
    /// What one student has paid and still owes for one group's fee in one month.
    /// </summary>
    public class PaymentLedgerRow
    {
        public Group Group { get; set; }
        public TelegramUser Student { get; set; }
        public decimal Paid { get; set; }
        public decimal Debt { get; set; }
    }
}
