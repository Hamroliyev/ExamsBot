// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ExamsBot.Models.Groups;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Models.Attendances
{
    /// <summary>
    /// Whether one student attended one group's lesson on one day.
    /// </summary>
    public class Attendance
    {
        public Guid AttendanceId { get; set; }

        [Required]
        public Guid GroupId { get; set; }

        [Required]
        public Guid StudentId { get; set; }

        // The lesson's calendar day in Tashkent, time part always 00:00
        public DateTime LessonDate { get; set; }

        public bool IsPresent { get; set; }

        [Required]
        public Guid MarkedById { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(GroupId))]
        public Group Group { get; set; }

        [ForeignKey(nameof(StudentId))]
        public TelegramUser Student { get; set; }

        [ForeignKey(nameof(MarkedById))]
        public TelegramUser MarkedBy { get; set; }
    }
}
