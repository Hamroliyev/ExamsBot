// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.CenterSettings;

namespace ExamsBot.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<CenterSetting> InsertCenterSettingAsync(CenterSetting centerSetting);
        IQueryable<CenterSetting> SelectAllCenterSettings();
        ValueTask<CenterSetting> SelectCenterSettingByIdAsync(Guid centerSettingId);
        ValueTask<CenterSetting> UpdateCenterSettingAsync(CenterSetting centerSetting);
        ValueTask<CenterSetting> DeleteCenterSettingAsync(CenterSetting centerSetting);
    }
}
