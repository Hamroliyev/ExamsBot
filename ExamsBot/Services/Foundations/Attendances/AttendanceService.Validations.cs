// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.Attendances;
using ExamsBot.Models.Attendances.Exceptions;

namespace ExamsBot.Services.Foundations.Attendances
{
    public partial class AttendanceService
    {
        private void ValidateAttendanceOnAdd(Attendance attendance)
        {
            ValidateAttendanceIsNotNull(attendance);
            ValidateAttendanceId(attendance.AttendanceId);
            ValidateAttendanceFields(attendance);

            if (IsDateNotRecent(attendance.CreatedAt))
            {
                throw new InvalidAttendanceException(
                    parameterName: nameof(Attendance.CreatedAt),
                    parameterValue: attendance.CreatedAt);
            }
        }

        private void ValidateAttendanceOnModify(Attendance attendance)
        {
            ValidateAttendanceIsNotNull(attendance);
            ValidateAttendanceId(attendance.AttendanceId);
            ValidateAttendanceFields(attendance);

            if (!attendance.UpdatedAt.HasValue || IsDateNotRecent(attendance.UpdatedAt.Value))
            {
                throw new InvalidAttendanceException(
                    parameterName: nameof(Attendance.UpdatedAt),
                    parameterValue: attendance.UpdatedAt);
            }
        }

        private static void ValidateAttendanceFields(Attendance attendance)
        {
            if (attendance.GroupId == default)
            {
                throw new InvalidAttendanceException(
                    parameterName: nameof(Attendance.GroupId),
                    parameterValue: attendance.GroupId);
            }

            if (attendance.StudentId == default)
            {
                throw new InvalidAttendanceException(
                    parameterName: nameof(Attendance.StudentId),
                    parameterValue: attendance.StudentId);
            }

            if (attendance.MarkedById == default)
            {
                throw new InvalidAttendanceException(
                    parameterName: nameof(Attendance.MarkedById),
                    parameterValue: attendance.MarkedById);
            }

            // A lesson date is a calendar day, never a moment within it
            if (attendance.LessonDate == default ||
                attendance.LessonDate != attendance.LessonDate.Date)
            {
                throw new InvalidAttendanceException(
                    parameterName: nameof(Attendance.LessonDate),
                    parameterValue: attendance.LessonDate);
            }

            if (attendance.CreatedAt == default)
            {
                throw new InvalidAttendanceException(
                    parameterName: nameof(Attendance.CreatedAt),
                    parameterValue: attendance.CreatedAt);
            }
        }

        private static void ValidateAttendanceId(Guid attendanceId)
        {
            if (attendanceId == default)
            {
                throw new InvalidAttendanceException(
                    parameterName: nameof(Attendance.AttendanceId),
                    parameterValue: attendanceId);
            }
        }

        private static void ValidateAttendanceIsNotNull(Attendance attendance)
        {
            if (attendance is null)
            {
                throw new NullAttendanceException();
            }
        }

        private static void ValidateStorageAttendance(Attendance storageAttendance, Guid attendanceId)
        {
            if (storageAttendance is null)
            {
                throw new NotFoundAttendanceException(attendanceId);
            }
        }

        private bool IsDateNotRecent(DateTime date)
        {
            DateTimeOffset currentDateTime =
                this.dateTimeBroker.GetCurrentDateTime();

            TimeSpan timeDifference = currentDateTime.Subtract(date);
            TimeSpan oneMinute = TimeSpan.FromMinutes(1);

            return timeDifference.Duration() > oneMinute;
        }
    }
}
