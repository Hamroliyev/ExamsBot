// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    /// <summary>
    /// Calendar days and months as people in the center see them: Tashkent time (UTC+5, no DST).
    /// </summary>
    public static class BotClock
    {
        private static readonly TimeSpan TashkentOffset = TimeSpan.FromHours(5);

        public static DateTime ToTashkent(DateTime utc) => utc.Add(TashkentOffset);
        public static DateTime ToUtc(DateTime tashkent) => tashkent.Subtract(TashkentOffset);
        public static DateTime TashkentDate(DateTime utc) => ToTashkent(utc).Date;
        public static DateTime TashkentToday() => TashkentDate(DateTime.UtcNow);
        public static DateTime MonthStart(DateTime date) => new DateTime(date.Year, date.Month, 1);
        public static DateTime CurrentMonth() => MonthStart(TashkentToday());
    }
}
