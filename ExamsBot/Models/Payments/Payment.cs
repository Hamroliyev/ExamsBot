// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExamsBot.Models.Groups;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Models.Payments
{
    /// <summary>
    /// A payment an admin recorded for a student's group fee. The bot only keeps the record;
    /// the money itself is taken outside the bot.
    /// </summary>
    public class Payment
    {
        public Guid PaymentId { get; set; }

        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public Guid GroupId { get; set; }

        // In so'm
        public decimal Amount { get; set; }

        // The month the payment is for: first day of that month, time part 00:00
        public DateTime PeriodMonth { get; set; }

        [Required]
        public Guid RecordedById { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(StudentId))]
        public TelegramUser Student { get; set; }

        [ForeignKey(nameof(GroupId))]
        public Group Group { get; set; }

        [ForeignKey(nameof(RecordedById))]
        public TelegramUser RecordedBy { get; set; }
    }
}
