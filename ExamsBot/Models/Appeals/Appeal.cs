// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Models.Appeals
{
    /// <summary>
    /// A message (murojaat) a student or parent sends to a teacher or to the administration,
    /// and the single answer it gets back.
    /// </summary>
    public class Appeal
    {
        public Guid AppealId { get; set; }

        // Short human-friendly number shown to people: "Murojaat №12"
        public int Number { get; set; }

        [Required]
        public Guid AuthorId { get; set; }

        // The teacher it is addressed to; null means the administration
        public Guid? RecipientId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Text { get; set; }

        public AppealStatus Status { get; set; } = AppealStatus.Open;

        [MaxLength(2000)]
        public string AnswerText { get; set; }

        // Who answered or closed it
        public Guid? HandledById { get; set; }
        public DateTime? HandledAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(AuthorId))]
        public TelegramUser Author { get; set; }

        [ForeignKey(nameof(RecipientId))]
        public TelegramUser Recipient { get; set; }

        [ForeignKey(nameof(HandledById))]
        public TelegramUser HandledBy { get; set; }
    }
}
