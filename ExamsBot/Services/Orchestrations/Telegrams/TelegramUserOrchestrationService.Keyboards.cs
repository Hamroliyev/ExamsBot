// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using ExamsBot.Models.TelegramUsers;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        // The main menu holds what a person needs every day; the rest is under "More".
        private static ReplyKeyboardMarkup MenuKeyboard(TelegramUserRole role)
        {
            var rows = new List<KeyboardButton[]>();

            switch (role)
            {
                case TelegramUserRole.Teacher:
                case TelegramUserRole.Admin:
                    rows.Add(Row(BotTexts.CreateExamButton, BotTexts.MyExamsButton));
                    rows.Add(Row(BotTexts.AttendanceButton, BotTexts.MyGroupsButton));
                    rows.Add(Row(BotTexts.AppealsInboxButton));
                    break;

                case TelegramUserRole.Student:
                    rows.Add(Row(BotTexts.SubmitAnswersButton));
                    rows.Add(Row(BotTexts.MyResultsButton, BotTexts.MyAttendanceButton));
                    rows.Add(Row(BotTexts.MyPaymentsButton, BotTexts.WriteAppealButton));
                    break;

                case TelegramUserRole.Parent:
                    rows.Add(Row(BotTexts.MyChildrenButton, BotTexts.AddChildButton));
                    rows.Add(Row(BotTexts.WriteAppealButton, BotTexts.MyAppealsButton));
                    break;
            }

            if (role == TelegramUserRole.Admin)
            {
                rows.Add(Row(BotTexts.PaymentsButton, BotTexts.WebPanelButton));
            }

            rows.Add(Row(BotTexts.MoreButton, BotTexts.HelpButton));

            return new ReplyKeyboardMarkup(rows) { ResizeKeyboard = true };
        }

        private static ReplyKeyboardMarkup MoreKeyboard(TelegramUserRole role)
        {
            var rows = new List<KeyboardButton[]>();

            switch (role)
            {
                case TelegramUserRole.Teacher:
                    rows.Add(Row(BotTexts.CreateGroupButton, BotTexts.AnnouncementButton));
                    break;

                case TelegramUserRole.Admin:
                    rows.Add(Row(BotTexts.CreateGroupButton, BotTexts.AssignTeacherButton));
                    rows.Add(Row(BotTexts.AnnouncementButton, BotTexts.StatisticsButton));
                    break;

                case TelegramUserRole.Student:
                    rows.Add(Row(BotTexts.JoinGroupButton, BotTexts.ParentCodeButton));
                    rows.Add(Row(BotTexts.MyAppealsButton, BotTexts.EnrollButton));
                    break;

                case TelegramUserRole.Parent:
                    rows.Add(Row(BotTexts.EnrollButton));
                    break;
            }

            rows.Add(Row(BotTexts.ContactButton, BotTexts.BackToMainButton));

            return new ReplyKeyboardMarkup(rows) { ResizeKeyboard = true };
        }

        private static ReplyKeyboardMarkup ConfirmNameKeyboard() =>
            new ReplyKeyboardMarkup(new[] { Row(BotTexts.ConfirmNameButton) })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

        private static ReplyKeyboardMarkup CancelKeyboard() =>
            new ReplyKeyboardMarkup(new[] { Row(BotTexts.CancelButton) })
            {
                ResizeKeyboard = true
            };

        private static ReplyKeyboardMarkup RoleKeyboard() =>
            new ReplyKeyboardMarkup(new[]
            {
                Row(BotTexts.RoleStudentButton),
                Row(BotTexts.RoleParentButton)
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

        private static ReplyKeyboardMarkup SharePhoneKeyboard() =>
            new ReplyKeyboardMarkup(new[]
            {
                new[] { KeyboardButton.WithRequestContact(BotTexts.SharePhoneButton) }
            })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

        // One inline button per row: (label, callback data)
        private static InlineKeyboardMarkup InlineList(
            IEnumerable<(string Label, string CallbackData)> buttons)
        {
            return new InlineKeyboardMarkup(buttons.Select(button =>
                new[] { InlineKeyboardButton.WithCallbackData(button.Label, button.CallbackData) }));
        }

        private static string Callback(string action, Guid id) => $"{action}:{id:N}";

        private static KeyboardButton[] Row(params string[] labels) =>
            labels.Select(label => new KeyboardButton(label)).ToArray();
    }
}
