// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Foundations.LoginCodes;
using ExamsBot.Services.Foundations.Telegrams;
using ExamsBot.Services.Processings.Appeals;
using ExamsBot.Services.Processings.Attendances;
using ExamsBot.Services.Processings.CenterSettings;
using ExamsBot.Services.Processings.Exams;
using ExamsBot.Services.Processings.Groups;
using ExamsBot.Services.Processings.Leads;
using ExamsBot.Services.Processings.ParentStudentRelationships;
using ExamsBot.Services.Processings.Payments;
using ExamsBot.Services.Processings.Results;
using ExamsBot.Services.Processings.StudentAssignments;
using ExamsBot.Services.Processings.Telegrams;
using Microsoft.Extensions.Configuration;
using Telegram.Bot.Types.ReplyMarkups;

namespace ExamsBot.Services.Orchestrations.Telegrams
{
    public partial class TelegramUserOrchestrationService : ITelegramUserOrchestrationService
    {
        private const string StartCommand = "/start";
        private const int ListSize = 10;
        private const int MaxListedRows = 60;

        private readonly ITelegramService telegramService;
        private readonly ITelegramUserProcessingService telegramUserProcessingService;
        private readonly IGroupProcessingService groupProcessingService;
        private readonly IExamProcessingService examProcessingService;
        private readonly IStudentAssignmentProcessingService studentAssignmentProcessingService;
        private readonly IResultProcessingService resultProcessingService;

        private readonly IParentStudentRelationshipProcessingService
            parentStudentRelationshipProcessingService;

        private readonly IAppealProcessingService appealProcessingService;
        private readonly IAttendanceProcessingService attendanceProcessingService;
        private readonly IPaymentProcessingService paymentProcessingService;
        private readonly ILeadProcessingService leadProcessingService;
        private readonly ICenterSettingProcessingService centerSettingProcessingService;
        private readonly ILoginCodeService loginCodeService;
        private readonly ILoggingBroker loggingBroker;
        private readonly string adminPanelUrl;
        private readonly HashSet<long> adminTelegramIds;

        public TelegramUserOrchestrationService(
            ITelegramService telegramService,
            ITelegramUserProcessingService telegramUserProcessingService,
            IGroupProcessingService groupProcessingService,
            IExamProcessingService examProcessingService,
            IStudentAssignmentProcessingService studentAssignmentProcessingService,
            IResultProcessingService resultProcessingService,
            IParentStudentRelationshipProcessingService parentStudentRelationshipProcessingService,
            IAppealProcessingService appealProcessingService,
            IAttendanceProcessingService attendanceProcessingService,
            IPaymentProcessingService paymentProcessingService,
            ILeadProcessingService leadProcessingService,
            ICenterSettingProcessingService centerSettingProcessingService,
            ILoginCodeService loginCodeService,
            ILoggingBroker loggingBroker,
            IConfiguration configuration)
        {
            this.telegramService = telegramService;
            this.telegramUserProcessingService = telegramUserProcessingService;
            this.groupProcessingService = groupProcessingService;
            this.examProcessingService = examProcessingService;
            this.studentAssignmentProcessingService = studentAssignmentProcessingService;
            this.resultProcessingService = resultProcessingService;

            this.parentStudentRelationshipProcessingService =
                parentStudentRelationshipProcessingService;

            this.appealProcessingService = appealProcessingService;
            this.attendanceProcessingService = attendanceProcessingService;
            this.paymentProcessingService = paymentProcessingService;
            this.leadProcessingService = leadProcessingService;
            this.centerSettingProcessingService = centerSettingProcessingService;
            this.loginCodeService = loginCodeService;
            this.loggingBroker = loggingBroker;
            this.adminPanelUrl = configuration["AdminPanel:Url"];

            long[] adminIds = configuration.GetSection("AdminTelegramIds").Get<long[]>();
            this.adminTelegramIds = new HashSet<long>(adminIds ?? Array.Empty<long>());
        }

        public async ValueTask<TelegramUserMessage> ProcessTelegramUserAsync(
            TelegramUserMessage telegramUserMessage)
        {
            TelegramUser user = await this.telegramUserProcessingService
                .UpsertTelegramUserAsync(telegramUserMessage.TelegramUser);

            user = await EnsureAdminRoleAsync(user);
            telegramUserMessage.TelegramUser = user;
            telegramUserMessage.TelegramUserId = user.Id;

            if (!user.IsFullyRegistered)
            {
                await RegisterAsync(telegramUserMessage);

                return telegramUserMessage;
            }

            if (telegramUserMessage.MessageType == TelegramUserMessageType.Callback)
            {
                await HandleCallbackAsync(
                    user,
                    callbackData: telegramUserMessage.MessageText,
                    messageId: (int)telegramUserMessage.MessageId);

                return telegramUserMessage;
            }

            if (telegramUserMessage.MessageType != TelegramUserMessageType.Text ||
                string.IsNullOrWhiteSpace(telegramUserMessage.MessageText))
            {
                await SendMenuAsync(user, BotTexts.UnknownCommand);

                return telegramUserMessage;
            }

            string text = telegramUserMessage.MessageText.Trim();

            if (TryGetStartPayload(text, out string startPayload))
            {
                await HandleStartAsync(user, startPayload);
            }
            else if (text == BotTexts.CancelButton || text == CancelCommand)
            {
                await ResetConversationAsync(user);
                await SendMenuAsync(user, BotTexts.Cancelled);
            }
            else if (await HandleMenuCommandAsync(user, text))
            {
                // A menu button always wins over an unfinished conversation
            }
            else if (user.ConversationState != ConversationState.None)
            {
                await HandleConversationAsync(user, text);
            }
            else
            {
                await SendMenuAsync(user, BotTexts.UnknownCommand);
            }

            return telegramUserMessage;
        }

        private async ValueTask<bool> HandleMenuCommandAsync(TelegramUser user, string text)
        {
            bool isStaff = IsStaff(user);
            bool isStudent = user.Role == TelegramUserRole.Student;
            bool isAdmin = user.Role == TelegramUserRole.Admin;
            bool isParent = user.Role == TelegramUserRole.Parent;
            bool canWriteAppeals = isStudent || isParent;

            switch (text)
            {
                case BotTexts.MoreButton:
                    await ShowMoreMenuAsync(user);
                    return true;

                case BotTexts.BackToMainButton:
                case MenuCommand:
                    await ResetConversationAsync(user);
                    await SendMenuAsync(user, BotTexts.MenuTitle);
                    return true;

                case BotTexts.HelpButton:
                case HelpCommand:
                    await ShowHelpAsync(user);
                    return true;

                case BotTexts.ContactButton:
                    await ResetConversationAsync(user);
                    await ShowContactAsync(user);
                    return true;

                case BotTexts.SubmitAnswersButton when isStudent:
                    await StartSubmissionAsync(user);
                    return true;

                case BotTexts.MyResultsButton when isStudent:
                    await ResetConversationAsync(user);
                    await ShowMyResultsAsync(user);
                    return true;

                case BotTexts.JoinGroupButton when isStudent:
                    await StartJoiningGroupAsync(user);
                    return true;

                case BotTexts.ParentCodeButton when isStudent:
                    await ShowParentLinkCodeAsync(user);
                    return true;

                case BotTexts.MyChildrenButton when isParent:
                    await ResetConversationAsync(user);
                    await ShowChildrenAsync(user);
                    return true;

                case BotTexts.AddChildButton when isParent:
                    await StartLinkingChildAsync(user);
                    return true;

                case BotTexts.EnrollButton when canWriteAppeals:
                    await StartLeadAsync(user);
                    return true;

                case BotTexts.WriteAppealButton when canWriteAppeals:
                    await StartAppealAsync(user);
                    return true;

                case BotTexts.MyAppealsButton when canWriteAppeals:
                    await ResetConversationAsync(user);
                    await ShowMyAppealsAsync(user);
                    return true;

                case BotTexts.AppealsInboxButton when isStaff:
                    await ResetConversationAsync(user);
                    await ShowOpenAppealsAsync(user);
                    return true;

                case BotTexts.AttendanceButton when isStaff:
                    await ResetConversationAsync(user);
                    await ShowAttendanceGroupsAsync(user);
                    return true;

                case BotTexts.MyAttendanceButton when isStudent:
                    await ResetConversationAsync(user);
                    await ShowMyAttendanceAsync(user);
                    return true;

                case BotTexts.PaymentsButton when isAdmin:
                    await ResetConversationAsync(user);
                    await ShowPaymentsMenuAsync(user);
                    return true;

                case BotTexts.MyPaymentsButton when isStudent:
                    await ResetConversationAsync(user);
                    await ShowMyPaymentsAsync(user);
                    return true;

                case BotTexts.WebPanelButton when isAdmin:
                    await ResetConversationAsync(user);
                    await ShowWebPanelLoginAsync(user);
                    return true;

                case BotTexts.AnnouncementButton when isStaff:
                    await StartAnnouncementAsync(user);
                    return true;

                case BotTexts.CreateExamButton when isStaff:
                    await StartExamCreationAsync(user);
                    return true;

                case BotTexts.MyExamsButton when isStaff:
                    await ResetConversationAsync(user);
                    await ShowExamsAsync(user);
                    return true;

                case BotTexts.CreateGroupButton when isStaff:
                    await StartGroupCreationAsync(user);
                    return true;

                case BotTexts.MyGroupsButton when isStaff:
                    await ResetConversationAsync(user);
                    await ShowGroupsAsync(user);
                    return true;

                case BotTexts.AssignTeacherButton when isAdmin:
                    await StartTeacherAssignmentAsync(user);
                    return true;

                case BotTexts.StatisticsButton when isAdmin:
                    await ResetConversationAsync(user);
                    await ShowStatisticsAsync(user);
                    return true;

                default:
                    return false;
            }
        }

        private async ValueTask HandleConversationAsync(TelegramUser user, string text)
        {
            switch (user.ConversationState)
            {
                case ConversationState.CreatingGroupName:
                    await CreateGroupFromNameAsync(user, text);
                    break;

                case ConversationState.CreatingExamName:
                    await ReceiveExamNameAsync(user, text);
                    break;

                case ConversationState.CreatingExamAnswerKey:
                    await ReceiveExamAnswerKeyAsync(user, text);
                    break;

                case ConversationState.RenamingGroup:
                    await RenameGroupFromTextAsync(user, text);
                    break;

                case ConversationState.WritingResultComment:
                    await SaveResultCommentAsync(user, text);
                    break;

                case ConversationState.WritingAnnouncement:
                    await SendAnnouncementAsync(user, text);
                    break;

                case ConversationState.CreatingExamGroup:
                case ConversationState.RemovingGroupStudent:
                case ConversationState.MarkingAttendance:
                case ConversationState.PaymentChoosingStudent:
                case ConversationState.PaymentChoosingPeriod:
                    await SendAsync(user, BotTexts.UseButtonsAbove);
                    break;

                case ConversationState.PaymentEnteringAmount:
                    await ReceivePaymentAmountAsync(user, text);
                    break;

                case ConversationState.SettingGroupFee:
                    await ReceiveGroupFeeAsync(user, text);
                    break;

                case ConversationState.SubmittingExamCode:
                    await ReceiveExamCodeAsync(user, text);
                    break;

                // Typing again while the preview is shown simply replaces the answers
                case ConversationState.SubmittingAnswers:
                case ConversationState.ConfirmingAnswers:
                    await ReceiveAnswersAsync(user, text);
                    break;

                case ConversationState.JoiningGroupCode:
                    await JoinGroupByCodeAsync(user, text);
                    break;

                case ConversationState.AssigningTeacherPhone:
                    await AssignTeacherByPhoneAsync(user, text);
                    break;

                case ConversationState.LinkingChildCode:
                    await LinkChildByCodeAsync(user, text);
                    break;

                case ConversationState.WritingLeadInterest:
                    await CreateLeadFromInterestAsync(user, text);
                    break;

                case ConversationState.WritingAppealText:
                    await CreateAppealFromTextAsync(user, text);
                    break;

                case ConversationState.AnsweringAppeal:
                    await AnswerAppealFromTextAsync(user, text);
                    break;

                default:
                    await ResetConversationAsync(user);
                    await SendMenuAsync(user, BotTexts.UnknownCommand);
                    break;
            }
        }

        // Callback data format: "<action>:<argument>"
        // messageId is the message the pressed button belongs to, so it can be edited in place.
        private async ValueTask HandleCallbackAsync(
            TelegramUser user,
            string callbackData,
            int messageId)
        {
            string[] parts = (callbackData ?? string.Empty).Split(':', 2);

            if (parts.Length != 2)
            {
                return;
            }

            string action = parts[0];
            string argument = parts[1];

            if (action == CallbackActions.Child)
            {
                if (user.Role == TelegramUserRole.Parent &&
                    Guid.TryParseExact(argument, "N", out Guid studentId))
                {
                    await ShowChildCardAsync(user, studentId);
                }

                return;
            }

            if (action == CallbackActions.SubmitExam || action == CallbackActions.ConfirmAnswers)
            {
                if (user.Role != TelegramUserRole.Student)
                {
                    return;
                }

                if (action == CallbackActions.ConfirmAnswers)
                {
                    await HandleAnswerConfirmationAsync(user, argument);
                }
                else if (Guid.TryParseExact(argument, "N", out Guid examId))
                {
                    await StartSubmissionForExamAsync(user, examId);
                }

                return;
            }

            if (action == CallbackActions.AppealRecipient)
            {
                if (user.Role == TelegramUserRole.Student || user.Role == TelegramUserRole.Parent)
                {
                    await SelectAppealRecipientAsync(user, argument);
                }

                return;
            }

            // Everything below is for teachers and admins only
            if (!IsStaff(user))
            {
                return;
            }

            bool isAdmin = user.Role == TelegramUserRole.Admin;

            if (action == CallbackActions.SaveAttendance)
            {
                await SaveAttendanceAsync(user, messageId);

                return;
            }

            if (action == CallbackActions.Payment)
            {
                if (isAdmin)
                {
                    await HandlePaymentCallbackAsync(user, argument);
                }

                return;
            }

            if (action == CallbackActions.SetExamDeadline)
            {
                await SetExamDeadlineAsync(user, argument);

                return;
            }

            if (action == CallbackActions.AnnouncementGroup)
            {
                await SelectAnnouncementGroupAsync(user, argument);

                return;
            }

            if (action == CallbackActions.AttendanceYesterday && argument == CallbackActions.Confirm)
            {
                await ShowAttendanceGroupsAsync(user, isYesterday: true);

                return;
            }

            if (action == CallbackActions.SelectExamGroup)
            {
                await CreateExamForSelectedGroupAsync(user, argument);

                return;
            }

            if (!Guid.TryParseExact(argument, "N", out Guid id))
            {
                return;
            }

            switch (action)
            {
                case CallbackActions.Group:
                    await ShowGroupCardAsync(user, id);
                    break;

                case CallbackActions.Exam:
                    await ShowExamCardAsync(user, id);
                    break;

                case CallbackActions.ExamResults:
                    await ShowExamResultsAsync(user, id);
                    break;

                case CallbackActions.CloseExam:
                    await CloseExamAsync(user, id);
                    break;

                case CallbackActions.ExamNonSubmitters:
                    await ShowExamNonSubmittersAsync(user, id);
                    break;

                case CallbackActions.RemindExam:
                    await RemindExamNonSubmittersAsync(user, id);
                    break;

                case CallbackActions.ExamQuestionAnalysis:
                    await ShowExamQuestionAnalysisAsync(user, id);
                    break;

                case CallbackActions.Appeal:
                    await ShowAppealCardAsync(user, id);
                    break;

                case CallbackActions.AnswerAppeal:
                    await StartAnsweringAppealAsync(user, id);
                    break;

                case CallbackActions.CloseAppeal:
                    await CloseAppealAsync(user, id);
                    break;

                case CallbackActions.AttendanceGroup:
                    await OpenAttendanceSheetAsync(user, id);
                    break;

                case CallbackActions.AttendanceYesterday:
                    await OpenAttendanceSheetAsync(user, id, isYesterday: true);
                    break;

                case CallbackActions.ResultsToComment:
                    await ShowResultsToCommentAsync(user, id);
                    break;

                case CallbackActions.CommentResult:
                    await StartCommentingResultAsync(user, id);
                    break;

                case CallbackActions.ExamDeadline:
                    await ShowExamDeadlineOptionsAsync(user, id);
                    break;

                case CallbackActions.RenameGroup:
                    await StartRenamingGroupAsync(user, id);
                    break;

                case CallbackActions.GroupStudentsToRemove:
                    await ShowGroupStudentsToRemoveAsync(user, id);
                    break;

                case CallbackActions.RemoveGroupStudent:
                    await RemoveGroupStudentAsync(user, id);
                    break;

                case CallbackActions.ToggleAttendance:
                    await ToggleAttendanceAsync(user, id, messageId);
                    break;

                // Money is the administration's business only
                case CallbackActions.PaymentGroup when isAdmin:
                    await SelectPaymentGroupAsync(user, id);
                    break;

                case CallbackActions.PaymentStudent when isAdmin:
                    await SelectPaymentStudentAsync(user, id);
                    break;

                case CallbackActions.GroupFee when isAdmin:
                    await StartSettingGroupFeeAsync(user, id);
                    break;
            }
        }

        // Users listed in AdminTelegramIds are always admins
        private async ValueTask<TelegramUser> EnsureAdminRoleAsync(TelegramUser user)
        {
            if (user.Role == TelegramUserRole.Admin ||
                !this.adminTelegramIds.Contains(user.TelegramId))
            {
                return user;
            }

            user.Role = TelegramUserRole.Admin;

            return await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);
        }

        private async ValueTask SetConversationAsync(
            TelegramUser user,
            ConversationState state,
            string data = null)
        {
            if (user.ConversationState == state && user.ConversationData == data)
            {
                return;
            }

            user.ConversationState = state;
            user.ConversationData = data;
            await this.telegramUserProcessingService.ModifyTelegramUserAsync(user);
        }

        private ValueTask ResetConversationAsync(TelegramUser user) =>
            SetConversationAsync(user, ConversationState.None);

        private async ValueTask SendAsync(
            TelegramUser user,
            string text,
            IReplyMarkup replyMarkup = null)
        {
            await this.telegramService.SendMessageAsync(
                userTelegramId: user.TelegramId,
                message: text,
                replyMarkup: replyMarkup);
        }

        private ValueTask SendMenuAsync(TelegramUser user, string text) =>
            SendAsync(user, text, MenuKeyboard(user.Role));

        // Notifications to other people must never break the sender's own flow
        // (the recipient may have blocked the bot).
        private async ValueTask TryNotifyAsync(
            TelegramUser recipient,
            string text,
            IReplyMarkup replyMarkup = null)
        {
            try
            {
                await SendAsync(recipient, text, replyMarkup);
            }
            catch (Exception exception)
            {
                this.loggingBroker.LogError(exception);
            }
        }

        private static bool IsStaff(TelegramUser user) =>
            user.Role == TelegramUserRole.Teacher || user.Role == TelegramUserRole.Admin;

        private static bool CanManage(TelegramUser user, Guid ownerId) =>
            user.Id == ownerId || user.Role == TelegramUserRole.Admin;

        private static class CallbackActions
        {
            public const string Group = "g";
            public const string Exam = "e";
            public const string ExamResults = "er";
            public const string CloseExam = "ec";
            public const string SelectExamGroup = "eg";
            public const string NoGroup = "none";
            public const string Child = "c";
            public const string AppealRecipient = "ar";
            public const string Appeal = "a";
            public const string AnswerAppeal = "aa";
            public const string CloseAppeal = "ax";
            public const string Administration = "admin";
            public const string AttendanceGroup = "atg";
            public const string ToggleAttendance = "att";
            public const string SaveAttendance = "ats";
            public const string Confirm = "ok";
            public const string Edit = "edit";
            public const string SubmitExam = "sx";
            public const string ExamDeadline = "edl";
            public const string ResultsToComment = "ecm";
            public const string CommentResult = "ecr";
            public const string SetExamDeadline = "eds";
            public const string AnnouncementGroup = "ang";
            public const string AllGroups = "all";
            public const string AttendanceYesterday = "aty";
            public const string RenameGroup = "gn";
            public const string GroupStudentsToRemove = "gr";
            public const string RemoveGroupStudent = "grs";
            public const string ExamNonSubmitters = "en";
            public const string RemindExam = "em";
            public const string ExamQuestionAnalysis = "eq";
            public const string ConfirmAnswers = "sc";
            public const string Payment = "p";
            public const string PaymentAdd = "add";
            public const string PaymentDebtors = "debt";
            public const string PaymentReport = "report";
            public const string PaymentRemind = "remind";
            public const string PaymentCurrentMonth = "cur";
            public const string PaymentPreviousMonth = "prev";
            public const string PaymentGroup = "pg";
            public const string PaymentStudent = "ps";
            public const string GroupFee = "gf";
        }
    }
}
