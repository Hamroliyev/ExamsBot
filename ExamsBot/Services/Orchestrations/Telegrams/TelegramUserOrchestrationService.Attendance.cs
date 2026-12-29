// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Attendances;
using ExamsBot.Models.Groups;
using ExamsBot.Models.TelegramUsers;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const char DataSeparator = '|';
        private const char IdSeparator = ',';
        private const string SheetDateFormat = "yyyy-MM-dd";

        // Keeps the unsaved sheet within the conversation data size
        private const int MaxAbsentInSheet = 50;

        // Teacher or admin: mark today's attendance — 1) choose the group,
        // 2) tap the absent students, 3) save. Nothing is stored until it is saved.
        // Yesterday's lesson can still be marked or corrected; older days cannot.
        private async ValueTask ShowAttendanceGroupsAsync(TelegramUser staff, bool isYesterday = false)
        {
            List<Group> groups = await RetrieveManagedGroupsAsync(staff);

            if (groups.Count == 0)
            {
                await SendMenuAsync(staff, BotTexts.NoGroups);

                return;
            }

            if (isYesterday)
            {
                await SendAsync(
                    staff,
                    BotTexts.ChooseYesterdayAttendanceGroup,
                    InlineList(groups.Select(group =>
                        (group.Name, Callback(CallbackActions.AttendanceYesterday, group.GroupId)))));

                return;
            }

            await SendAsync(
                staff,
                BotTexts.ChooseAttendanceGroup,
                InlineList(groups
                    .Select(group => (group.Name, Callback(CallbackActions.AttendanceGroup, group.GroupId)))
                    .Append((
                        BotTexts.YesterdayLessonButton,
                        $"{CallbackActions.AttendanceYesterday}:{CallbackActions.Confirm}"))));
        }

        private async ValueTask OpenAttendanceSheetAsync(
            TelegramUser staff,
            Guid groupId,
            bool isYesterday = false)
        {
            Group group = await RetrieveManagedGroupAsync(staff, groupId);

            if (group is null)
            {
                return;
            }

            List<TelegramUser> students = await RetrieveGroupStudentsAsync(groupId);

            if (students.Count == 0)
            {
                await SendAsync(staff, BotTexts.GroupHasNoStudents);

                return;
            }

            DateTime lessonDate = BotClock.TashkentToday().AddDays(isYesterday ? -1 : 0);

            // Reopening an already saved lesson continues from what was saved
            List<Attendance> saved = await this.attendanceProcessingService
                .RetrieveAttendancesByLessonAsync(groupId, lessonDate);

            var sheet = new AttendanceSheet
            {
                GroupId = groupId,
                LessonDate = lessonDate,
                AbsentStudentIds = saved
                    .Where(attendance => !attendance.IsPresent)
                    .Select(attendance => attendance.StudentId)
                    .ToHashSet()
            };

            await SetConversationAsync(staff, ConversationState.MarkingAttendance, sheet.Encode());

            await SendAsync(
                staff,
                BuildSheetText(group, sheet, students),
                BuildSheetKeyboard(sheet, students));
        }

        private async ValueTask ToggleAttendanceAsync(TelegramUser staff, Guid studentId, int messageId)
        {
            AttendanceSheet sheet = await RetrieveOpenSheetAsync(staff);

            if (sheet is null)
            {
                return;
            }

            Group group = await RetrieveManagedGroupAsync(staff, sheet.GroupId);

            if (group is null)
            {
                return;
            }

            List<TelegramUser> students = await RetrieveGroupStudentsAsync(sheet.GroupId);

            if (students.All(student => student.Id != studentId))
            {
                return;
            }

            if (!sheet.AbsentStudentIds.Remove(studentId))
            {
                if (sheet.AbsentStudentIds.Count >= MaxAbsentInSheet)
                {
                    await SendAsync(staff, BotTexts.TooManyAbsent);

                    return;
                }

                sheet.AbsentStudentIds.Add(studentId);
            }

            await SetConversationAsync(staff, ConversationState.MarkingAttendance, sheet.Encode());

            await this.telegramService.EditMessageAsync(
                userTelegramId: staff.TelegramId,
                messageId: messageId,
                message: BuildSheetText(group, sheet, students),
                replyMarkup: BuildSheetKeyboard(sheet, students));
        }

        private async ValueTask SaveAttendanceAsync(TelegramUser staff, int messageId)
        {
            AttendanceSheet sheet = await RetrieveOpenSheetAsync(staff);

            if (sheet is null)
            {
                return;
            }

            Group group = await RetrieveManagedGroupAsync(staff, sheet.GroupId);

            if (group is null)
            {
                return;
            }

            List<TelegramUser> students = await RetrieveGroupStudentsAsync(sheet.GroupId);

            List<Guid> becameAbsent = await this.attendanceProcessingService.SaveLessonAttendanceAsync(
                groupId: sheet.GroupId,
                lessonDate: sheet.LessonDate,
                studentIds: students.Select(student => student.Id),
                absentStudentIds: sheet.AbsentStudentIds,
                markedById: staff.Id);

            await ResetConversationAsync(staff);

            List<string> absentNames = students
                .Where(student => sheet.AbsentStudentIds.Contains(student.Id))
                .Select(student => student.FullName)
                .ToList();

            // The sheet turns into its summary, so it cannot be edited by old buttons
            await this.telegramService.EditMessageAsync(
                userTelegramId: staff.TelegramId,
                messageId: messageId,
                message: BotTexts.AttendanceSaved(
                    groupName: group.Name,
                    lessonDate: sheet.LessonDate,
                    presentCount: students.Count - absentNames.Count,
                    absentNames: absentNames));

            // Parents hear once about each child who became absent with this save
            foreach (TelegramUser student in students.Where(student => becameAbsent.Contains(student.Id)))
            {
                await NotifyParentsAsync(student.Id, BotTexts.ChildAbsentNotification(
                    childName: student.FullName,
                    groupName: group.Name,
                    lessonDate: sheet.LessonDate));
            }
        }

        // Student: own attendance this month
        private async ValueTask ShowMyAttendanceAsync(TelegramUser student) =>
            await SendMenuAsync(student, await BuildAttendanceSummaryAsync(student.Id));

        private async ValueTask<string> BuildAttendanceSummaryAsync(Guid studentId)
        {
            DateTime today = BotClock.TashkentToday();
            DateTime monthStart = BotClock.MonthStart(today);

            List<Attendance> attendances = await this.attendanceProcessingService
                .RetrieveAttendancesByStudentIdAsync(studentId, monthStart, today);

            if (attendances.Count == 0)
            {
                return BotTexts.NoAttendanceThisMonth(monthStart);
            }

            return BotTexts.AttendanceSummary(
                month: monthStart,
                lessonCount: attendances.Count,
                presentCount: attendances.Count(attendance => attendance.IsPresent),
                absentDates: attendances
                    .Where(attendance => !attendance.IsPresent)
                    .Select(attendance => attendance.LessonDate)
                    .ToList());
        }

        // The sheet being marked, or null (after telling the user) when its buttons are stale:
        // the conversation moved on, or the day changed since it was opened.
        private async ValueTask<AttendanceSheet> RetrieveOpenSheetAsync(TelegramUser staff)
        {
            AttendanceSheet sheet = staff.ConversationState == ConversationState.MarkingAttendance
                ? AttendanceSheet.Decode(staff.ConversationData)
                : null;

            if (sheet is null || !IsMarkableLessonDate(sheet.LessonDate))
            {
                await SendAsync(staff, BotTexts.AttendanceSheetExpired);

                return null;
            }

            return sheet;
        }

        private static bool IsMarkableLessonDate(DateTime lessonDate)
        {
            DateTime today = BotClock.TashkentToday();

            return lessonDate == today || lessonDate == today.AddDays(-1);
        }

        // Admins manage every group; a teacher only their own
        private async ValueTask<List<Group>> RetrieveManagedGroupsAsync(TelegramUser staff) =>
            staff.Role == TelegramUserRole.Admin
                ? await this.groupProcessingService.RetrieveAllActiveGroupsAsync()
                : await this.groupProcessingService.RetrieveGroupsByTeacherIdAsync(staff.Id);

        // Returns the group only when the user may manage it; otherwise tells them and returns null.
        private async ValueTask<Group> RetrieveManagedGroupAsync(TelegramUser staff, Guid groupId)
        {
            Group group = await this.groupProcessingService.RetrieveGroupByIdAsync(groupId);

            if (group is null || !CanManage(staff, group.TeacherId))
            {
                await SendAsync(staff, BotTexts.NotFound);

                return null;
            }

            return group;
        }

        // Always in the same order, so a sheet's rows never jump around
        private async ValueTask<List<TelegramUser>> RetrieveGroupStudentsAsync(Guid groupId)
        {
            List<Guid> studentIds = await this.groupProcessingService
                .RetrieveStudentIdsByGroupIdAsync(groupId);

            List<TelegramUser> students = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(studentIds);

            return students
                .OrderBy(student => student.FullName)
                .ThenBy(student => student.Id)
                .Take(MaxListedRows)
                .ToList();
        }

        private static string BuildSheetText(
            Group group,
            AttendanceSheet sheet,
            List<TelegramUser> students)
        {
            int absentCount = students.Count(student => sheet.AbsentStudentIds.Contains(student.Id));

            return BotTexts.AttendanceSheet(
                groupName: group.Name,
                lessonDate: sheet.LessonDate,
                presentCount: students.Count - absentCount,
                absentCount: absentCount);
        }

        private static InlineKeyboardMarkup BuildSheetKeyboard(
            AttendanceSheet sheet,
            List<TelegramUser> students)
        {
            IEnumerable<(string, string)> buttons = students
                .Select(student => (
                    BotTexts.AttendanceStudentLabel(
                        student.FullName,
                        isPresent: !sheet.AbsentStudentIds.Contains(student.Id)),
                    Callback(CallbackActions.ToggleAttendance, student.Id)))
                .Append((
                    BotTexts.SaveAttendanceButton,
                    $"{CallbackActions.SaveAttendance}:{CallbackActions.Confirm}"));

            return InlineList(buttons);
        }

        // An attendance sheet that is being marked but is not saved yet.
        // Kept in the conversation data as "<groupId>|<date>|<absentId>,<absentId>".
        private sealed class AttendanceSheet
        {
            public Guid GroupId { get; set; }
            public DateTime LessonDate { get; set; }
            public HashSet<Guid> AbsentStudentIds { get; set; } = new HashSet<Guid>();

            public string Encode()
            {
                string date = LessonDate.ToString(SheetDateFormat, CultureInfo.InvariantCulture);
                string absent = string.Join(IdSeparator, AbsentStudentIds.Select(id => id.ToString("N")));

                return $"{GroupId:N}{DataSeparator}{date}{DataSeparator}{absent}";
            }

            public static AttendanceSheet Decode(string data)
            {
                string[] parts = (data ?? string.Empty).Split(DataSeparator);

                bool isValid = parts.Length == 3
                    & Guid.TryParseExact(parts[0], "N", out Guid groupId)
                    & DateTime.TryParseExact(
                        parts.ElementAtOrDefault(1),
                        SheetDateFormat,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime lessonDate);

                if (!isValid)
                {
                    return null;
                }

                var sheet = new AttendanceSheet { GroupId = groupId, LessonDate = lessonDate };

                foreach (string id in parts[2].Split(IdSeparator, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (Guid.TryParseExact(id, "N", out Guid studentId))
                    {
                        sheet.AbsentStudentIds.Add(studentId);
                    }
                }

                return sheet;
            }
        }
    }
}
