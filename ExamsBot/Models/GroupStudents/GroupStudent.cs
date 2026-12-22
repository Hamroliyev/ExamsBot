// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExamsBot.Models.Groups;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Models.GroupStudents
{
    /// <summary>
    /// Membership of a student in a group.
    /// </summary>
    public class GroupStudent
    {
        public Guid GroupStudentId { get; set; }

        [Required]
        public Guid GroupId { get; set; }

        [Required]
        public Guid StudentId { get; set; }

        public DateTime JoinedAt { get; set; }

        [ForeignKey(nameof(GroupId))]
        public Group Group { get; set; }

        [ForeignKey(nameof(StudentId))]
        public TelegramUser Student { get; set; }
    }
}
