// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.ComponentModel.DataAnnotations;

namespace ExamsBot.Models.CenterSettings
{
    /// <summary>
    /// One named value the administration can change without touching the code or the server.
    /// </summary>
    public class CenterSetting
    {
        public Guid CenterSettingId { get; set; }

        // One of CenterSettingKeys; unique
        [Required]
        [MaxLength(100)]
        public string Key { get; set; }

        [MaxLength(2000)]
        public string Value { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public static class CenterSettingKeys
    {
        // How to pay (card number, cashier's hours...), shown with debts and reminders
        public const string PaymentDetails = "PaymentDetails";

        // Phone, address and so on, shown by the bot's "contact" button
        public const string ContactInfo = "ContactInfo";

        // The Tashkent date ("yyyy-MM-dd") the admins' daily summary was last sent for
        public const string LastDailySummaryDate = "LastDailySummaryDate";
    }
}
