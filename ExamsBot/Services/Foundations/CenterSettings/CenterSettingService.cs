// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.CenterSettings;

namespace ExamsBot.Services.Foundations.CenterSettings
{
    public partial class CenterSettingService : ICenterSettingService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public CenterSettingService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<CenterSetting> AddCenterSettingAsync(CenterSetting centerSetting) =>
            TryCatch(async () =>
            {
                ValidateCenterSettingOnAdd(centerSetting);

                return await this.storageBroker.InsertCenterSettingAsync(centerSetting);
            });

        public IQueryable<CenterSetting> RetrieveAllCenterSettings() =>
            TryCatch(() => this.storageBroker.SelectAllCenterSettings());

        public ValueTask<CenterSetting> RetrieveCenterSettingByIdAsync(Guid centerSettingId) =>
            TryCatch(async () =>
            {
                ValidateCenterSettingId(centerSettingId);

                CenterSetting maybeCenterSetting =
                    await this.storageBroker.SelectCenterSettingByIdAsync(centerSettingId);

                ValidateStorageCenterSetting(maybeCenterSetting, centerSettingId);

                return maybeCenterSetting;
            });

        public ValueTask<CenterSetting> ModifyCenterSettingAsync(CenterSetting centerSetting) =>
            TryCatch(async () =>
            {
                ValidateCenterSettingOnModify(centerSetting);

                CenterSetting maybeCenterSetting =
                    await this.storageBroker.SelectCenterSettingByIdAsync(centerSetting.CenterSettingId);

                ValidateStorageCenterSetting(maybeCenterSetting, centerSetting.CenterSettingId);

                return await this.storageBroker.UpdateCenterSettingAsync(centerSetting);
            });

        public ValueTask<CenterSetting> RemoveCenterSettingAsync(CenterSetting centerSetting) =>
            TryCatch(async () =>
            {
                ValidateCenterSettingIsNotNull(centerSetting);
                ValidateCenterSettingId(centerSetting.CenterSettingId);

                CenterSetting maybeCenterSetting =
                    await this.storageBroker.SelectCenterSettingByIdAsync(centerSetting.CenterSettingId);

                ValidateStorageCenterSetting(maybeCenterSetting, centerSetting.CenterSettingId);

                return await this.storageBroker.DeleteCenterSettingAsync(maybeCenterSetting);
            });
    }
}
