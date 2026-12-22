// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Foundations.TelegramUsers;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.Telegrams
{
    public class TelegramUserProcessingService : ITelegramUserProcessingService
    {
        private const int NationalNumberLength = 9;
        private const int MinPhoneDigits = 7;

        private readonly ITelegramUserService telegramUserService;

        public TelegramUserProcessingService(ITelegramUserService telegramUserService)
        {
            this.telegramUserService = telegramUserService;
        }

        public async ValueTask<TelegramUser> UpsertTelegramUserAsync(TelegramUser telegramUser)
        {
            TelegramUser maybeTelegramUser =
                await this.telegramUserService.RetrieveAllTelegramUsers()
                    .FirstOrDefaultAsync(user => user.TelegramId == telegramUser.TelegramId);

            return maybeTelegramUser is null
                ? await this.telegramUserService.AddTelegramUserAsync(telegramUser)
                : maybeTelegramUser;
        }

        public async ValueTask<TelegramUser> ModifyTelegramUserAsync(TelegramUser telegramUser)
        {
            telegramUser.UpdatedAt = DateTime.UtcNow;

            return await this.telegramUserService.ModifyTelegramUserAsync(telegramUser);
        }

        public IQueryable<TelegramUser> RetrieveAllTelegramUsers() =>
            this.telegramUserService.RetrieveAllTelegramUsers();

        public async ValueTask<TelegramUser> RetrieveTelegramUserByIdAsync(Guid telegramUserId) =>
            await this.telegramUserService.RetrieveAllTelegramUsers()
                .FirstOrDefaultAsync(user => user.Id == telegramUserId);

        public async ValueTask<TelegramUser> RetrieveTelegramUserByPhoneNumberAsync(string phoneNumber)
        {
            string digits = KeepDigits(phoneNumber);

            if (digits.Length < MinPhoneDigits)
            {
                return null;
            }

            List<TelegramUser> usersWithPhone =
                await this.telegramUserService.RetrieveAllTelegramUsers()
                    .Where(user => user.PhoneNumber != null && user.PhoneNumber != "")
                    .ToListAsync();

            return usersWithPhone.FirstOrDefault(user =>
                IsSamePhone(KeepDigits(user.PhoneNumber), digits));
        }

        public async ValueTask<List<TelegramUser>> RetrieveTelegramUsersByIdsAsync(
            IEnumerable<Guid> telegramUserIds)
        {
            List<Guid> ids = telegramUserIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new List<TelegramUser>();
            }

            return await this.telegramUserService.RetrieveAllTelegramUsers()
                .Where(user => ids.Contains(user.Id))
                .ToListAsync();
        }

        public async ValueTask<List<TelegramUser>> RetrieveAdminsAsync() =>
            await this.telegramUserService.RetrieveAllTelegramUsers()
                .Where(user => user.Role == TelegramUserRole.Admin && user.IsFullyRegistered)
                .ToListAsync();

        public async ValueTask<string> RetrieveOrCreateParentLinkCodeAsync(TelegramUser student)
        {
            if (!string.IsNullOrWhiteSpace(student.ParentLinkCode))
            {
                return student.ParentLinkCode;
            }

            student.ParentLinkCode = await GenerateUniqueParentLinkCodeAsync();
            await ModifyTelegramUserAsync(student);

            return student.ParentLinkCode;
        }

        public async ValueTask<TelegramUser> RetrieveStudentByParentLinkCodeAsync(string parentLinkCode)
        {
            string code = (parentLinkCode ?? string.Empty).Trim();

            if (code.Length == 0)
            {
                return null;
            }

            return await this.telegramUserService.RetrieveAllTelegramUsers()
                .FirstOrDefaultAsync(user =>
                    user.ParentLinkCode == code && user.Role == TelegramUserRole.Student);
        }

        private async ValueTask<string> GenerateUniqueParentLinkCodeAsync()
        {
            while (true)
            {
                string code = RandomNumberGenerator.GetInt32(10000000, 100000000).ToString();

                bool isTaken = await this.telegramUserService.RetrieveAllTelegramUsers()
                    .AnyAsync(user => user.ParentLinkCode == code);

                if (!isTaken)
                {
                    return code;
                }
            }
        }

        // Numbers match when equal, or when both carry the same national (last 9) digits,
        // so "+998 90 123 45 67" and "901234567" are the same phone.
        private static bool IsSamePhone(string first, string second)
        {
            if (first == second)
            {
                return true;
            }

            return first.Length >= NationalNumberLength
                && second.Length >= NationalNumberLength
                && first[^NationalNumberLength..] == second[^NationalNumberLength..];
        }

        private static string KeepDigits(string value) =>
            new string((value ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
    }
}
