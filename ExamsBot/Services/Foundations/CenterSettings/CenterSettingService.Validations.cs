// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.CenterSettings;
using ExamsBot.Models.CenterSettings.Exceptions;

namespace ExamsBot.Services.Foundations.CenterSettings
{
    public partial class CenterSettingService
    {
        private void ValidateCenterSettingOnAdd(CenterSetting centerSetting)
        {
            ValidateCenterSettingIsNotNull(centerSetting);
            ValidateCenterSettingId(centerSetting.CenterSettingId);
            ValidateCenterSettingFields(centerSetting);

            if (IsDateNotRecent(centerSetting.CreatedAt))
            {
                throw new InvalidCenterSettingException(
                    parameterName: nameof(CenterSetting.CreatedAt),
                    parameterValue: centerSetting.CreatedAt);
            }
        }

        private void ValidateCenterSettingOnModify(CenterSetting centerSetting)
        {
            ValidateCenterSettingIsNotNull(centerSetting);
            ValidateCenterSettingId(centerSetting.CenterSettingId);
            ValidateCenterSettingFields(centerSetting);

            if (!centerSetting.UpdatedAt.HasValue || IsDateNotRecent(centerSetting.UpdatedAt.Value))
            {
                throw new InvalidCenterSettingException(
                    parameterName: nameof(CenterSetting.UpdatedAt),
                    parameterValue: centerSetting.UpdatedAt);
            }
        }

        private static void ValidateCenterSettingFields(CenterSetting centerSetting)
        {
            if (String.IsNullOrWhiteSpace(centerSetting.Key))
            {
                throw new InvalidCenterSettingException(
                    parameterName: nameof(CenterSetting.Key),
                    parameterValue: centerSetting.Key);
            }

            if (centerSetting.CreatedAt == default)
            {
                throw new InvalidCenterSettingException(
                    parameterName: nameof(CenterSetting.CreatedAt),
                    parameterValue: centerSetting.CreatedAt);
            }
        }

        private static void ValidateCenterSettingId(Guid centerSettingId)
        {
            if (centerSettingId == default)
            {
                throw new InvalidCenterSettingException(
                    parameterName: nameof(CenterSetting.CenterSettingId),
                    parameterValue: centerSettingId);
            }
        }

        private static void ValidateCenterSettingIsNotNull(CenterSetting centerSetting)
        {
            if (centerSetting is null)
            {
                throw new NullCenterSettingException();
            }
        }

        private static void ValidateStorageCenterSetting(
            CenterSetting storageCenterSetting,
            Guid centerSettingId)
        {
            if (storageCenterSetting is null)
            {
                throw new NotFoundCenterSettingException(centerSettingId);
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
