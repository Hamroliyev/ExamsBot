// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Globalization;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.Leads;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Orchestrations.Telegrams;

namespace ExamsBot.Pages
{
    /// <summary>
    /// How the panel writes money, dates and names, the same way the bot does.
    /// </summary>
    public static class PanelFormat
    {
        private const string MonthParameterFormat = "yyyy-MM";

        public static string Money(decimal amount) => BotTexts.Money(amount);
        public static string MonthName(DateTime month) => BotTexts.MonthName(month);
        public static string RoleName(TelegramUserRole role) => BotTexts.RoleName(role);

        public static string Percent(decimal value) =>
            value.ToString("0.#", CultureInfo.InvariantCulture) + "%";

        // A stored UTC moment, shown in Tashkent time
        public static string Moment(DateTime utc) =>
            BotClock.ToTashkent(utc).ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);

        // A calendar day (lesson date), not a moment
        public static string Day(DateTime date) =>
            date.ToString("dd.MM", CultureInfo.InvariantCulture);

        public static string StatusName(AppealStatus status) => status switch
        {
            AppealStatus.Answered => "Javob berilgan",
            AppealStatus.Closed => "Yopilgan",
            _ => "Javob kutilmoqda"
        };

        public static string StatusClass(AppealStatus status) => status switch
        {
            AppealStatus.Answered => "badge badge-ok",
            AppealStatus.Closed => "badge badge-muted",
            _ => "badge badge-warn"
        };

        public static string LeadStatusName(LeadStatus status) => status switch
        {
            LeadStatus.Contacted => "Bog'lanildi",
            LeadStatus.Enrolled => "O'qishga kirdi",
            LeadStatus.Rejected => "Rad etildi",
            _ => "Yangi"
        };

        public static string LeadSourceName(LeadSource source) =>
            source == LeadSource.Bot ? "Bot" : "Qo'lda kiritilgan";

        public static string MonthParameter(DateTime month) =>
            month.ToString(MonthParameterFormat, CultureInfo.InvariantCulture);

        // The month from a "yyyy-MM" query value, or the current month when it is missing or wrong
        public static DateTime ParseMonth(string value)
        {
            bool isValid = DateTime.TryParseExact(
                value,
                MonthParameterFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime month);

            return isValid ? BotClock.MonthStart(month) : BotClock.CurrentMonth();
        }

        public static string Excerpt(string text, int maxLength) =>
            string.IsNullOrEmpty(text) || text.Length <= maxLength
                ? text
                : text.Substring(0, maxLength) + "…";
    }
}
