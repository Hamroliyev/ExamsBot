// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Processings.Telegrams
{
    public interface ITelegramUserProcessingService
    {
        ValueTask<TelegramUser> UpsertTelegramUserAsync(TelegramUser telegramUser);
        ValueTask<TelegramUser> ModifyTelegramUserAsync(TelegramUser telegramUser);
        IQueryable<TelegramUser> RetrieveAllTelegramUsers();
        ValueTask<TelegramUser> RetrieveTelegramUserByIdAsync(Guid telegramUserId);
        ValueTask<TelegramUser> RetrieveTelegramUserByPhoneNumberAsync(string phoneNumber);
        ValueTask<List<TelegramUser>> RetrieveTelegramUsersByIdsAsync(IEnumerable<Guid> telegramUserIds);
        ValueTask<List<TelegramUser>> RetrieveAdminsAsync();
        ValueTask<string> RetrieveOrCreateParentLinkCodeAsync(TelegramUser student);
        ValueTask<TelegramUser> RetrieveStudentByParentLinkCodeAsync(string parentLinkCode);
    }
}
