// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.GroupStudents;

namespace ExamsBot.Services.Foundations.GroupStudents
{
    public partial class GroupStudentService : IGroupStudentService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public GroupStudentService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<GroupStudent> AddGroupStudentAsync(GroupStudent groupStudent) =>
            TryCatch(async () =>
            {
                ValidateGroupStudentOnAdd(groupStudent);

                return await this.storageBroker.InsertGroupStudentAsync(groupStudent);
            });

        public IQueryable<GroupStudent> RetrieveAllGroupStudents() =>
            TryCatch(() => this.storageBroker.SelectAllGroupStudents());

        public ValueTask<GroupStudent> RetrieveGroupStudentByIdAsync(Guid groupStudentId) =>
            TryCatch(async () =>
            {
                ValidateGroupStudentId(groupStudentId);

                GroupStudent maybeGroupStudent =
                    await this.storageBroker.SelectGroupStudentByIdAsync(groupStudentId);

                ValidateStorageGroupStudent(maybeGroupStudent, groupStudentId);

                return maybeGroupStudent;
            });

        public ValueTask<GroupStudent> ModifyGroupStudentAsync(GroupStudent groupStudent) =>
            TryCatch(async () =>
            {
                ValidateGroupStudentOnModify(groupStudent);

                GroupStudent maybeGroupStudent =
                    await this.storageBroker.SelectGroupStudentByIdAsync(groupStudent.GroupStudentId);

                ValidateStorageGroupStudent(maybeGroupStudent, groupStudent.GroupStudentId);

                return await this.storageBroker.UpdateGroupStudentAsync(groupStudent);
            });

        public ValueTask<GroupStudent> RemoveGroupStudentAsync(GroupStudent groupStudent) =>
            TryCatch(async () =>
            {
                ValidateGroupStudentIsNotNull(groupStudent);
                ValidateGroupStudentId(groupStudent.GroupStudentId);

                GroupStudent maybeGroupStudent =
                    await this.storageBroker.SelectGroupStudentByIdAsync(groupStudent.GroupStudentId);

                ValidateStorageGroupStudent(maybeGroupStudent, groupStudent.GroupStudentId);

                return await this.storageBroker.DeleteGroupStudentAsync(maybeGroupStudent);
            });
    }
}
