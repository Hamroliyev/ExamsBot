// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.CenterSettings;
using ExamsBot.Services.Foundations.CenterSettings;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.CenterSettings
{
    public interface ICenterSettingProcessingService
    {
        // The setting's text, or null when it was never set or was cleared
        ValueTask<string> RetrieveValueAsync(string key);

        // An empty value clears the setting
        ValueTask SaveValueAsync(string key, string value);
    }

    public class CenterSettingProcessingService : ICenterSettingProcessingService
    {
        private readonly ICenterSettingService centerSettingService;

        public CenterSettingProcessingService(ICenterSettingService centerSettingService)
        {
            this.centerSettingService = centerSettingService;
        }

        public async ValueTask<string> RetrieveValueAsync(string key)
        {
            CenterSetting setting = await RetrieveSettingAsync(key);

            return string.IsNullOrWhiteSpace(setting?.Value) ? null : setting.Value;
        }

        public async ValueTask SaveValueAsync(string key, string value)
        {
            string text = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            CenterSetting setting = await RetrieveSettingAsync(key);
            DateTime now = DateTime.UtcNow;

            if (setting is null)
            {
                await this.centerSettingService.AddCenterSettingAsync(new CenterSetting
                {
                    CenterSettingId = Guid.NewGuid(),
                    Key = key,
                    Value = text,
                    CreatedAt = now
                });

                return;
            }

            if (setting.Value == text)
            {
                return;
            }

            setting.Value = text;
            setting.UpdatedAt = now;
            await this.centerSettingService.ModifyCenterSettingAsync(setting);
        }

        private async ValueTask<CenterSetting> RetrieveSettingAsync(string key) =>
            await this.centerSettingService.RetrieveAllCenterSettings()
                .FirstOrDefaultAsync(setting => setting.Key == key);
    }
}
