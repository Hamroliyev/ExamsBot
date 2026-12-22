// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Foundations.ParentStudentRelationships
{
    public partial class ParentStudentRelationshipService : IParentStudentRelationshipService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ParentStudentRelationshipService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<ParentStudentRelationship> AddParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship) =>
            TryCatch(async () =>
            {
                ValidateParentStudentRelationshipOnAdd(parentStudentRelationship);

                return await this.storageBroker.InsertParentStudentRelationshipAsync(parentStudentRelationship);
            });

        public IQueryable<ParentStudentRelationship> RetrieveAllParentStudentRelationships() =>
            TryCatch(() => this.storageBroker.SelectAllParentStudentRelationships());

        public ValueTask<ParentStudentRelationship> RetrieveParentStudentRelationshipByIdAsync(Guid parentStudentRelationshipId) =>
            TryCatch(async () =>
            {
                ValidateParentStudentRelationshipId(parentStudentRelationshipId);

                ParentStudentRelationship maybeParentStudentRelationship =
                    await this.storageBroker.SelectParentStudentRelationshipByIdAsync(parentStudentRelationshipId);

                ValidateStorageParentStudentRelationship(maybeParentStudentRelationship, parentStudentRelationshipId);

                return maybeParentStudentRelationship;
            });

        public ValueTask<ParentStudentRelationship> ModifyParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship) =>
            TryCatch(async () =>
            {
                ValidateParentStudentRelationshipOnModify(parentStudentRelationship);

                ParentStudentRelationship maybeParentStudentRelationship =
                    await this.storageBroker.SelectParentStudentRelationshipByIdAsync(parentStudentRelationship.ParentStudentRelationshipId);

                ValidateStorageParentStudentRelationship(maybeParentStudentRelationship, parentStudentRelationship.ParentStudentRelationshipId);

                return await this.storageBroker.UpdateParentStudentRelationshipAsync(parentStudentRelationship);
            });

        public ValueTask<ParentStudentRelationship> RemoveParentStudentRelationshipAsync(ParentStudentRelationship parentStudentRelationship) =>
            TryCatch(async () =>
            {
                ValidateParentStudentRelationshipIsNotNull(parentStudentRelationship);
                ValidateParentStudentRelationshipId(parentStudentRelationship.ParentStudentRelationshipId);

                ParentStudentRelationship maybeParentStudentRelationship =
                    await this.storageBroker.SelectParentStudentRelationshipByIdAsync(parentStudentRelationship.ParentStudentRelationshipId);

                ValidateStorageParentStudentRelationship(maybeParentStudentRelationship, parentStudentRelationship.ParentStudentRelationshipId);

                return await this.storageBroker.DeleteParentStudentRelationshipAsync(maybeParentStudentRelationship);
            });
    }
}
