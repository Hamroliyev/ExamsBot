// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.GroupStudents;
using ExamsBot.Models.GroupStudents.Exceptions;

namespace ExamsBot.Services.Foundations.GroupStudents
{
    public partial class GroupStudentService
    {
        private void ValidateGroupStudentOnAdd(GroupStudent groupStudent)
        {
            ValidateGroupStudentIsNotNull(groupStudent);
            ValidateGroupStudentId(groupStudent.GroupStudentId);
            ValidateGroupStudentFields(groupStudent);

            if (IsDateNotRecent(groupStudent.JoinedAt))
            {
                throw new InvalidGroupStudentException(
                    parameterName: nameof(GroupStudent.JoinedAt),
                    parameterValue: groupStudent.JoinedAt);
            }
        }

        private static void ValidateGroupStudentOnModify(GroupStudent groupStudent)
        {
            ValidateGroupStudentIsNotNull(groupStudent);
            ValidateGroupStudentId(groupStudent.GroupStudentId);
            ValidateGroupStudentFields(groupStudent);
        }

        private static void ValidateGroupStudentFields(GroupStudent groupStudent)
        {
            if (groupStudent.GroupId == default)
            {
                throw new InvalidGroupStudentException(
                    parameterName: nameof(GroupStudent.GroupId),
                    parameterValue: groupStudent.GroupId);
            }

            if (groupStudent.StudentId == default)
            {
                throw new InvalidGroupStudentException(
                    parameterName: nameof(GroupStudent.StudentId),
                    parameterValue: groupStudent.StudentId);
            }

            if (groupStudent.JoinedAt == default)
            {
                throw new InvalidGroupStudentException(
                    parameterName: nameof(GroupStudent.JoinedAt),
                    parameterValue: groupStudent.JoinedAt);
            }
        }

        private static void ValidateGroupStudentId(Guid groupStudentId)
        {
            if (groupStudentId == default)
            {
                throw new InvalidGroupStudentException(
                    parameterName: nameof(GroupStudent.GroupStudentId),
                    parameterValue: groupStudentId);
            }
        }

        private static void ValidateGroupStudentIsNotNull(GroupStudent groupStudent)
        {
            if (groupStudent is null)
            {
                throw new NullGroupStudentException();
            }
        }

        private static void ValidateStorageGroupStudent(
            GroupStudent storageGroupStudent,
            Guid groupStudentId)
        {
            if (storageGroupStudent is null)
            {
                throw new NotFoundGroupStudentException(groupStudentId);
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
