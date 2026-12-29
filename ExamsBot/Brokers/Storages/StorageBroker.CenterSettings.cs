// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.CenterSettings;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<CenterSetting> CenterSettings { get; set; }

        public async ValueTask<CenterSetting> InsertCenterSettingAsync(CenterSetting centerSetting) =>
            await InsertAsync(centerSetting);

        public IQueryable<CenterSetting> SelectAllCenterSettings() =>
            SelectAll<CenterSetting>();

        public async ValueTask<CenterSetting> SelectCenterSettingByIdAsync(Guid centerSettingId) =>
            await SelectAsync<CenterSetting>(centerSettingId);

        public async ValueTask<CenterSetting> UpdateCenterSettingAsync(CenterSetting centerSetting) =>
            await UpdateAsync(centerSetting);

        public async ValueTask<CenterSetting> DeleteCenterSettingAsync(CenterSetting centerSetting) =>
            await DeleteAsync(centerSetting);
    }
}
