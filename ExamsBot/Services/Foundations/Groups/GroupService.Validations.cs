// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.Groups;
using ExamsBot.Models.Groups.Exceptions;

namespace ExamsBot.Services.Foundations.Groups
{
    public partial class GroupService
    {
        private void ValidateGroupOnAdd(Group group)
        {
            ValidateGroupIsNotNull(group);
            ValidateGroupId(group.GroupId);
            ValidateGroupFields(group);

            if (group.UpdatedAt.HasValue && group.UpdatedAt != group.CreatedAt)
            {
                throw new InvalidGroupException(
                    parameterName: nameof(Group.UpdatedAt),
                    parameterValue: group.UpdatedAt);
            }

            if (IsDateNotRecent(group.CreatedAt))
            {
                throw new InvalidGroupException(
                    parameterName: nameof(Group.CreatedAt),
                    parameterValue: group.CreatedAt);
            }
        }

        private void ValidateGroupOnModify(Group group)
        {
            ValidateGroupIsNotNull(group);
            ValidateGroupId(group.GroupId);
            ValidateGroupFields(group);

            if (!group.UpdatedAt.HasValue || IsDateNotRecent(group.UpdatedAt.Value))
            {
                throw new InvalidGroupException(
                    parameterName: nameof(Group.UpdatedAt),
                    parameterValue: group.UpdatedAt);
            }
        }

        private static void ValidateGroupFields(Group group)
        {
            if (String.IsNullOrWhiteSpace(group.Name))
            {
                throw new InvalidGroupException(
                    parameterName: nameof(Group.Name),
                    parameterValue: group.Name);
            }

            if (String.IsNullOrWhiteSpace(group.JoinCode))
            {
                throw new InvalidGroupException(
                    parameterName: nameof(Group.JoinCode),
                    parameterValue: group.JoinCode);
            }

            if (group.TeacherId == default)
            {
                throw new InvalidGroupException(
                    parameterName: nameof(Group.TeacherId),
                    parameterValue: group.TeacherId);
            }

            if (group.CreatedAt == default)
            {
                throw new InvalidGroupException(
                    parameterName: nameof(Group.CreatedAt),
                    parameterValue: group.CreatedAt);
            }
        }

        private static void ValidateGroupId(Guid groupId)
        {
            if (groupId == default)
            {
                throw new InvalidGroupException(
                    parameterName: nameof(Group.GroupId),
                    parameterValue: groupId);
            }
        }

        private static void ValidateGroupIsNotNull(Group group)
        {
            if (group is null)
            {
                throw new NullGroupException();
            }
        }

        private static void ValidateStorageGroup(Group storageGroup, Guid groupId)
        {
            if (storageGroup is null)
            {
                throw new NotFoundGroupException(groupId);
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
