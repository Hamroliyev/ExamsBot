// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExamsBot.Models.GroupStudents;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Models.Groups
{
    /// <summary>
    /// A study group (class) led by one teacher. Students join it with the join code.
    /// </summary>
    public class Group
    {
        public Guid GroupId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public Guid TeacherId { get; set; }

        // Code students send to the bot to join this group
        [Required]
        [MaxLength(20)]
        public string JoinCode { get; set; }

        public bool IsActive { get; set; } = true;

        // Monthly fee per student in so'm; 0 means the group has no fee
        public decimal MonthlyFee { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(TeacherId))]
        public TelegramUser Teacher { get; set; }

        public ICollection<GroupStudent> Students { get; set; } = new List<GroupStudent>();
    }
}
