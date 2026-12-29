// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.CenterSettings;

namespace ExamsBot.Services.Foundations.CenterSettings
{
    public interface ICenterSettingService
    {
        ValueTask<CenterSetting> AddCenterSettingAsync(CenterSetting centerSetting);
        IQueryable<CenterSetting> RetrieveAllCenterSettings();
        ValueTask<CenterSetting> RetrieveCenterSettingByIdAsync(Guid centerSettingId);
        ValueTask<CenterSetting> ModifyCenterSettingAsync(CenterSetting centerSetting);
        ValueTask<CenterSetting> RemoveCenterSettingAsync(CenterSetting centerSetting);
    }
}
