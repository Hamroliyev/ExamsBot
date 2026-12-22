// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.Appeals;

namespace ExamsBot.Services.Foundations.Appeals
{
    public partial class AppealService : IAppealService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public AppealService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Appeal> AddAppealAsync(Appeal appeal) =>
            TryCatch(async () =>
            {
                ValidateAppealOnAdd(appeal);

                return await this.storageBroker.InsertAppealAsync(appeal);
            });

        public IQueryable<Appeal> RetrieveAllAppeals() =>
            TryCatch(() => this.storageBroker.SelectAllAppeals());

        public ValueTask<Appeal> RetrieveAppealByIdAsync(Guid appealId) =>
            TryCatch(async () =>
            {
                ValidateAppealId(appealId);

                Appeal maybeAppeal =
                    await this.storageBroker.SelectAppealByIdAsync(appealId);

                ValidateStorageAppeal(maybeAppeal, appealId);

                return maybeAppeal;
            });

        public ValueTask<Appeal> ModifyAppealAsync(Appeal appeal) =>
            TryCatch(async () =>
            {
                ValidateAppealOnModify(appeal);

                Appeal maybeAppeal =
                    await this.storageBroker.SelectAppealByIdAsync(appeal.AppealId);

                ValidateStorageAppeal(maybeAppeal, appeal.AppealId);

                return await this.storageBroker.UpdateAppealAsync(appeal);
            });

        public ValueTask<Appeal> RemoveAppealAsync(Appeal appeal) =>
            TryCatch(async () =>
            {
                ValidateAppealIsNotNull(appeal);
                ValidateAppealId(appeal.AppealId);

                Appeal maybeAppeal =
                    await this.storageBroker.SelectAppealByIdAsync(appeal.AppealId);

                ValidateStorageAppeal(maybeAppeal, appeal.AppealId);

                return await this.storageBroker.DeleteAppealAsync(maybeAppeal);
            });
    }
}
