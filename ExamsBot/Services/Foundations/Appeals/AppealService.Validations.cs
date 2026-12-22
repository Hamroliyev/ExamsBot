// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.Appeals.Exceptions;

namespace ExamsBot.Services.Foundations.Appeals
{
    public partial class AppealService
    {
        private void ValidateAppealOnAdd(Appeal appeal)
        {
            ValidateAppealIsNotNull(appeal);
            ValidateAppealId(appeal.AppealId);
            ValidateAppealFields(appeal);

            if (appeal.Status != AppealStatus.Open)
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.Status),
                    parameterValue: appeal.Status);
            }

            if (IsDateNotRecent(appeal.CreatedAt))
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.CreatedAt),
                    parameterValue: appeal.CreatedAt);
            }
        }

        private void ValidateAppealOnModify(Appeal appeal)
        {
            ValidateAppealIsNotNull(appeal);
            ValidateAppealId(appeal.AppealId);
            ValidateAppealFields(appeal);

            if (!appeal.UpdatedAt.HasValue || IsDateNotRecent(appeal.UpdatedAt.Value))
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.UpdatedAt),
                    parameterValue: appeal.UpdatedAt);
            }

            // An answered appeal must carry its answer and who gave it
            if (appeal.Status == AppealStatus.Answered &&
                (String.IsNullOrWhiteSpace(appeal.AnswerText) || appeal.HandledById is null))
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.AnswerText),
                    parameterValue: appeal.AnswerText);
            }
        }

        private static void ValidateAppealFields(Appeal appeal)
        {
            if (appeal.Number <= 0)
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.Number),
                    parameterValue: appeal.Number);
            }

            if (appeal.AuthorId == default)
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.AuthorId),
                    parameterValue: appeal.AuthorId);
            }

            if (appeal.RecipientId == appeal.AuthorId)
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.RecipientId),
                    parameterValue: appeal.RecipientId);
            }

            if (String.IsNullOrWhiteSpace(appeal.Text))
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.Text),
                    parameterValue: appeal.Text);
            }

            if (appeal.CreatedAt == default)
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.CreatedAt),
                    parameterValue: appeal.CreatedAt);
            }
        }

        private static void ValidateAppealId(Guid appealId)
        {
            if (appealId == default)
            {
                throw new InvalidAppealException(
                    parameterName: nameof(Appeal.AppealId),
                    parameterValue: appealId);
            }
        }

        private static void ValidateAppealIsNotNull(Appeal appeal)
        {
            if (appeal is null)
            {
                throw new NullAppealException();
            }
        }

        private static void ValidateStorageAppeal(Appeal storageAppeal, Guid appealId)
        {
            if (storageAppeal is null)
            {
                throw new NotFoundAppealException(appealId);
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
