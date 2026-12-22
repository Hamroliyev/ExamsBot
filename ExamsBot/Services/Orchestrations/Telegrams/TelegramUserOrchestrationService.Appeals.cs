// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.TelegramUsers;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService
    {
        private const int MaxAppealTextLength = 2000;

        // Student or parent: write an appeal — 1) choose who it goes to, 2) write the text
        private async ValueTask StartAppealAsync(TelegramUser author)
        {
            await ResetConversationAsync(author);
            List<TelegramUser> teachers = await RetrieveTeachersOfAsync(author);

            // Nobody to choose from: it goes to the administration
            if (teachers.Count == 0)
            {
                await AskAppealTextAsync(author, recipient: null);

                return;
            }

            IEnumerable<(string, string)> buttons = teachers
                .Select(teacher => (
                    $"👩‍🏫 {teacher.FullName}",
                    Callback(CallbackActions.AppealRecipient, teacher.Id)))
                .Prepend((
                    BotTexts.AdministrationButton,
                    $"{CallbackActions.AppealRecipient}:{CallbackActions.Administration}"));

            await SendAsync(author, BotTexts.ChooseAppealRecipient, InlineList(buttons));
        }

        private async ValueTask SelectAppealRecipientAsync(TelegramUser author, string argument)
        {
            if (argument == CallbackActions.Administration)
            {
                await AskAppealTextAsync(author, recipient: null);

                return;
            }

            // Only the author's own teachers can be chosen, whatever the button data says
            TelegramUser teacher = Guid.TryParseExact(argument, "N", out Guid teacherId)
                ? (await RetrieveTeachersOfAsync(author)).FirstOrDefault(user => user.Id == teacherId)
                : null;

            if (teacher is null)
            {
                await SendAsync(author, BotTexts.NotFound);

                return;
            }

            await AskAppealTextAsync(author, teacher);
        }

        private async ValueTask AskAppealTextAsync(TelegramUser author, TelegramUser recipient)
        {
            await SetConversationAsync(
                author,
                ConversationState.WritingAppealText,
                data: recipient?.Id.ToString("N") ?? CallbackActions.Administration);

            await SendAsync(
                author,
                BotTexts.AskAppealText(RecipientName(recipient)),
                CancelKeyboard());
        }

        private async ValueTask CreateAppealFromTextAsync(TelegramUser author, string text)
        {
            if (text.Length > MaxAppealTextLength)
            {
                await SendAsync(author, BotTexts.AppealTextTooLong);

                return;
            }

            TelegramUser recipient = Guid.TryParseExact(author.ConversationData, "N", out Guid recipientId)
                ? await this.telegramUserProcessingService.RetrieveTelegramUserByIdAsync(recipientId)
                : null;

            Appeal appeal = await this.appealProcessingService
                .CreateAppealAsync(author.Id, recipient?.Id, text);

            await ResetConversationAsync(author);

            await SendMenuAsync(
                author,
                BotTexts.AppealCreated(appeal.Number, RecipientName(recipient)));

            List<TelegramUser> receivers = recipient is not null
                ? new List<TelegramUser> { recipient }
                : await this.telegramUserProcessingService.RetrieveAdminsAsync();

            string notification = BotTexts.NewAppealNotification(
                BuildAppealCard(appeal, author, recipient));

            foreach (TelegramUser receiver in receivers)
            {
                await TryNotifyAsync(receiver, notification, AppealActionButtons(appeal));
            }
        }

        // Student or parent: own appeals with their answers
        private async ValueTask ShowMyAppealsAsync(TelegramUser author)
        {
            List<Appeal> appeals = await this.appealProcessingService
                .RetrieveRecentAppealsByAuthorIdAsync(author.Id, ListSize);

            if (appeals.Count == 0)
            {
                await SendMenuAsync(author, BotTexts.NoMyAppeals);

                return;
            }

            Dictionary<Guid, TelegramUser> recipientsById = await RetrieveUsersByIdAsync(
                appeals.Where(appeal => appeal.RecipientId is not null)
                    .Select(appeal => appeal.RecipientId.Value));

            List<string> lines = appeals
                .Select(appeal => BotTexts.MyAppealLine(
                    number: appeal.Number,
                    recipientName: RecipientName(appeal.RecipientId is null
                        ? null
                        : recipientsById.GetValueOrDefault(appeal.RecipientId.Value)),
                    status: appeal.Status,
                    text: appeal.Text,
                    answerText: appeal.AnswerText))
                .ToList();

            foreach (string message in BotTexts.SplitIntoMessages(BotTexts.MyAppealsTitle, lines))
            {
                await SendMenuAsync(author, message);
            }
        }

        // Teacher or admin: appeals waiting for an answer
        private async ValueTask ShowOpenAppealsAsync(TelegramUser staff)
        {
            // Admins see every open appeal; a teacher only the ones addressed to them
            List<Appeal> appeals = await this.appealProcessingService.RetrieveOpenAppealsAsync(
                recipientId: staff.Role == TelegramUserRole.Admin ? null : staff.Id,
                count: ListSize);

            if (appeals.Count == 0)
            {
                await SendMenuAsync(staff, BotTexts.NoOpenAppeals);

                return;
            }

            Dictionary<Guid, TelegramUser> authorsById =
                await RetrieveUsersByIdAsync(appeals.Select(appeal => appeal.AuthorId));

            await SendAsync(staff, BotTexts.ChooseAppeal, InlineList(appeals.Select(appeal => (
                BotTexts.AppealListLabel(
                    appeal.Number,
                    authorsById.GetValueOrDefault(appeal.AuthorId)?.FullName),
                Callback(CallbackActions.Appeal, appeal.AppealId)))));
        }

        private async ValueTask ShowAppealCardAsync(TelegramUser staff, Guid appealId)
        {
            Appeal appeal = await RetrieveManagedAppealAsync(staff, appealId);

            if (appeal is null)
            {
                return;
            }

            Dictionary<Guid, TelegramUser> peopleById = await RetrieveUsersByIdAsync(
                new[] { appeal.AuthorId }.Concat(appeal.RecipientId is null
                    ? Array.Empty<Guid>()
                    : new[] { appeal.RecipientId.Value }));

            string card = BuildAppealCard(
                appeal,
                author: peopleById.GetValueOrDefault(appeal.AuthorId),
                recipient: appeal.RecipientId is null
                    ? null
                    : peopleById.GetValueOrDefault(appeal.RecipientId.Value));

            await SendAsync(
                staff,
                card,
                appeal.Status == AppealStatus.Open ? AppealActionButtons(appeal) : null);
        }

        private async ValueTask StartAnsweringAppealAsync(TelegramUser staff, Guid appealId)
        {
            Appeal appeal = await RetrieveOpenManagedAppealAsync(staff, appealId);

            if (appeal is null)
            {
                return;
            }

            await SetConversationAsync(
                staff,
                ConversationState.AnsweringAppeal,
                data: appeal.AppealId.ToString("N"));

            await SendAsync(staff, BotTexts.AskAppealAnswer(appeal.Number), CancelKeyboard());
        }

        private async ValueTask AnswerAppealFromTextAsync(TelegramUser staff, string answerText)
        {
            if (answerText.Length > MaxAppealTextLength)
            {
                await SendAsync(staff, BotTexts.AppealTextTooLong);

                return;
            }

            Appeal appeal = Guid.TryParseExact(staff.ConversationData, "N", out Guid appealId)
                ? await RetrieveOpenManagedAppealAsync(staff, appealId)
                : null;

            await ResetConversationAsync(staff);

            if (appeal is null)
            {
                await SendMenuAsync(staff, BotTexts.MenuTitle);

                return;
            }

            await this.appealProcessingService.AnswerAppealAsync(appeal, staff.Id, answerText);
            await SendMenuAsync(staff, BotTexts.AppealAnswered(appeal.Number));

            TelegramUser author = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(appeal.AuthorId);

            if (author is not null)
            {
                await TryNotifyAsync(author, BotTexts.AppealAnswerNotification(
                    number: appeal.Number,
                    text: appeal.Text,
                    answerText: answerText,
                    answeredByName: staff.FullName));
            }
        }

        private async ValueTask CloseAppealAsync(TelegramUser staff, Guid appealId)
        {
            Appeal appeal = await RetrieveOpenManagedAppealAsync(staff, appealId);

            if (appeal is null)
            {
                return;
            }

            await this.appealProcessingService.CloseAppealAsync(appeal, staff.Id);
            await SendAsync(staff, BotTexts.AppealClosed(appeal.Number));

            TelegramUser author = await this.telegramUserProcessingService
                .RetrieveTelegramUserByIdAsync(appeal.AuthorId);

            if (author is not null)
            {
                await TryNotifyAsync(author, BotTexts.AppealClosedNotification(appeal.Number));
            }
        }

        // Returns the appeal only when the staff member may handle it; otherwise tells them and returns null.
        private async ValueTask<Appeal> RetrieveManagedAppealAsync(TelegramUser staff, Guid appealId)
        {
            Appeal appeal = await this.appealProcessingService.RetrieveAppealByIdAsync(appealId);

            bool canHandle = appeal is not null
                && (staff.Role == TelegramUserRole.Admin || appeal.RecipientId == staff.Id);

            if (!canHandle)
            {
                await SendAsync(staff, BotTexts.NotFound);

                return null;
            }

            return appeal;
        }

        private async ValueTask<Appeal> RetrieveOpenManagedAppealAsync(TelegramUser staff, Guid appealId)
        {
            Appeal appeal = await RetrieveManagedAppealAsync(staff, appealId);

            if (appeal is not null && appeal.Status != AppealStatus.Open)
            {
                await SendAsync(staff, BotTexts.AppealAlreadyHandled(appeal.Number));

                return null;
            }

            return appeal;
        }

        // Teachers the author can write to: of the groups a student is in,
        // or, for a parent, of the groups their children are in.
        private async ValueTask<List<TelegramUser>> RetrieveTeachersOfAsync(TelegramUser author)
        {
            List<Guid> studentIds = author.Role == TelegramUserRole.Parent
                ? await this.parentStudentRelationshipProcessingService
                    .RetrieveStudentIdsByParentIdAsync(author.Id)
                : new List<Guid> { author.Id };

            List<Guid> teacherIds = await this.groupProcessingService
                .RetrieveTeacherIdsByStudentIdsAsync(studentIds);

            List<TelegramUser> teachers = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(teacherIds);

            return teachers
                .Where(teacher => teacher.Id != author.Id)
                .OrderBy(teacher => teacher.FullName)
                .ToList();
        }

        private async ValueTask<Dictionary<Guid, TelegramUser>> RetrieveUsersByIdAsync(
            IEnumerable<Guid> userIds)
        {
            List<TelegramUser> users = await this.telegramUserProcessingService
                .RetrieveTelegramUsersByIdsAsync(userIds);

            return users.ToDictionary(user => user.Id);
        }

        private static string BuildAppealCard(Appeal appeal, TelegramUser author, TelegramUser recipient) =>
            BotTexts.AppealCard(
                number: appeal.Number,
                authorName: author?.FullName,
                authorRole: author?.Role ?? TelegramUserRole.Student,
                authorPhoneNumber: author?.PhoneNumber,
                recipientName: RecipientName(recipient),
                createdAtUtc: appeal.CreatedAt,
                status: appeal.Status,
                text: appeal.Text,
                answerText: appeal.AnswerText);

        private static string RecipientName(TelegramUser recipient) =>
            recipient?.FullName ?? BotTexts.Administration;

        private static Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup AppealActionButtons(Appeal appeal) =>
            InlineList(new[]
            {
                (BotTexts.AnswerAppealButton, Callback(CallbackActions.AnswerAppeal, appeal.AppealId)),
                (BotTexts.CloseAppealButton, Callback(CallbackActions.CloseAppeal, appeal.AppealId))
            });
    }
}
