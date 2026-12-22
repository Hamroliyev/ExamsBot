// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Models.Leads
{
    /// <summary>
    /// Someone who showed interest in studying at the center and should be contacted.
    /// </summary>
    public class Lead
    {
        public Guid LeadId { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(30)]
        public string PhoneNumber { get; set; }

        // What they want to study, in their own words
        [MaxLength(500)]
        public string Interest { get; set; }

        public LeadSource Source { get; set; }
        public LeadStatus Status { get; set; } = LeadStatus.New;

        // The administration's own notes about the contact
        [MaxLength(1000)]
        public string Note { get; set; }

        // The bot user who left the request; null when an admin typed the lead in
        public Guid? TelegramUserId { get; set; }

        // The admin who last changed the status or the note
        public Guid? HandledById { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(TelegramUserId))]
        public TelegramUser TelegramUser { get; set; }

        [ForeignKey(nameof(HandledById))]
        public TelegramUser HandledBy { get; set; }
    }

    public enum LeadSource
    {
        Bot = 0,     // Left through the bot
        Manual = 1   // Typed in by an admin (a call, a visit)
    }

    public enum LeadStatus
    {
        New = 0,        // Nobody has contacted them yet
        Contacted = 1,  // Talked to, still deciding
        Enrolled = 2,   // Became a student
        Rejected = 3    // Not interested, or could not be reached
    }
}
