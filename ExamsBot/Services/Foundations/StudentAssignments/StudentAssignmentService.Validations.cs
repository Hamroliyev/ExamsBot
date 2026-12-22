// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.Assignments;
using ExamsBot.Models.Assignments.Exceptions;

namespace ExamsBot.Services.Foundations.StudentAssignments
{
    public partial class StudentAssignmentService
    {
        private void ValidateStudentAssignmentOnAdd(StudentAssignment studentAssignment)
        {
            ValidateStudentAssignmentIsNotNull(studentAssignment);
            ValidateStudentAssignmentId(studentAssignment.AssignmentId);
            ValidateStudentAssignmentFields(studentAssignment);

            if (IsDateNotRecent(studentAssignment.AssignedAt))
            {
                throw new InvalidAssignmentException(
                    parameterName: nameof(StudentAssignment.AssignedAt),
                    parameterValue: studentAssignment.AssignedAt);
            }
        }

        private static void ValidateStudentAssignmentOnModify(StudentAssignment studentAssignment)
        {
            ValidateStudentAssignmentIsNotNull(studentAssignment);
            ValidateStudentAssignmentId(studentAssignment.AssignmentId);
            ValidateStudentAssignmentFields(studentAssignment);
        }

        private static void ValidateStudentAssignmentFields(StudentAssignment studentAssignment)
        {
            if (studentAssignment.StudentId == default)
            {
                throw new InvalidAssignmentException(
                    parameterName: nameof(StudentAssignment.StudentId),
                    parameterValue: studentAssignment.StudentId);
            }

            if (studentAssignment.ExamId == default)
            {
                throw new InvalidAssignmentException(
                    parameterName: nameof(StudentAssignment.ExamId),
                    parameterValue: studentAssignment.ExamId);
            }

            if (studentAssignment.AssignedByTeacherId == default)
            {
                throw new InvalidAssignmentException(
                    parameterName: nameof(StudentAssignment.AssignedByTeacherId),
                    parameterValue: studentAssignment.AssignedByTeacherId);
            }

            if (studentAssignment.AssignedAt == default)
            {
                throw new InvalidAssignmentException(
                    parameterName: nameof(StudentAssignment.AssignedAt),
                    parameterValue: studentAssignment.AssignedAt);
            }

            if (studentAssignment.AttemptsUsed < 0 ||
                studentAssignment.AttemptsUsed > studentAssignment.MaxAttemptsAllowed)
            {
                throw new InvalidAssignmentException(
                    parameterName: nameof(StudentAssignment.AttemptsUsed),
                    parameterValue: studentAssignment.AttemptsUsed);
            }
        }

        private static void ValidateStudentAssignmentId(Guid studentAssignmentId)
        {
            if (studentAssignmentId == default)
            {
                throw new InvalidAssignmentException(
                    parameterName: nameof(StudentAssignment.AssignmentId),
                    parameterValue: studentAssignmentId);
            }
        }

        private static void ValidateStudentAssignmentIsNotNull(StudentAssignment studentAssignment)
        {
            if (studentAssignment is null)
            {
                throw new NullAssignmentException();
            }
        }

        private static void ValidateStorageStudentAssignment(
            StudentAssignment storageStudentAssignment,
            Guid studentAssignmentId)
        {
            if (storageStudentAssignment is null)
            {
                throw new NotFoundAssignmentException(studentAssignmentId);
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
