// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.Groups;

namespace ExamsBot.Services.Foundations.Groups
{
    public partial class GroupService : IGroupService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public GroupService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Group> AddGroupAsync(Group group) =>
            TryCatch(async () =>
            {
                ValidateGroupOnAdd(group);

                return await this.storageBroker.InsertGroupAsync(group);
            });

        public IQueryable<Group> RetrieveAllGroups() =>
            TryCatch(() => this.storageBroker.SelectAllGroups());

        public ValueTask<Group> RetrieveGroupByIdAsync(Guid groupId) =>
            TryCatch(async () =>
            {
                ValidateGroupId(groupId);

                Group maybeGroup =
                    await this.storageBroker.SelectGroupByIdAsync(groupId);

                ValidateStorageGroup(maybeGroup, groupId);

                return maybeGroup;
            });

        public ValueTask<Group> ModifyGroupAsync(Group group) =>
            TryCatch(async () =>
            {
                ValidateGroupOnModify(group);

                Group maybeGroup =
                    await this.storageBroker.SelectGroupByIdAsync(group.GroupId);

                ValidateStorageGroup(maybeGroup, group.GroupId);

                return await this.storageBroker.UpdateGroupAsync(group);
            });

        public ValueTask<Group> RemoveGroupAsync(Group group) =>
            TryCatch(async () =>
            {
                ValidateGroupIsNotNull(group);
                ValidateGroupId(group.GroupId);

                Group maybeGroup =
                    await this.storageBroker.SelectGroupByIdAsync(group.GroupId);

                ValidateStorageGroup(maybeGroup, group.GroupId);

                return await this.storageBroker.DeleteGroupAsync(maybeGroup);
            });
    }
}
