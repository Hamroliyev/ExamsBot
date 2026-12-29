// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

namespace ExamsBot.Models.TelegramUsers
{
    /// <summary>
    /// What the bot is currently waiting for from the user in a multi-step action.
    /// </summary>
    public enum ConversationState
    {
        None = 0,

        // Not registered yet: an invitation link was opened and waits for registration to finish
        PendingStart = 5,

        // Teacher: creating a group
        CreatingGroupName = 10,
        RenamingGroup = 11,
        RemovingGroupStudent = 12,

        // Teacher: creating an exam
        CreatingExamName = 20,
        CreatingExamAnswerKey = 21,
        CreatingExamGroup = 22,

        // Student: submitting answers
        SubmittingExamCode = 30,
        SubmittingAnswers = 31,
        ConfirmingAnswers = 32,

        // Student: joining a group
        JoiningGroupCode = 40,

        // Admin: promoting a user to teacher
        AssigningTeacherPhone = 50,

        // Parent: linking a child with the child's code
        LinkingChildCode = 60,

        // Student or parent: writing an appeal; teacher or admin: answering one
        WritingAppealText = 70,
        AnsweringAppeal = 71,

        // Admin: recording a payment, setting a group's monthly fee
        PaymentChoosingStudent = 80,
        PaymentChoosingPeriod = 81,
        PaymentEnteringAmount = 82,
        SettingGroupFee = 83,

        // Teacher or admin: marking today's attendance sheet
        MarkingAttendance = 90,

        // Student or parent: asking to be enrolled in a course
        WritingLeadInterest = 100,

        // Teacher or admin: writing an announcement to a group
        WritingAnnouncement = 110,

        // Teacher or admin: writing a comment on a student's result
        WritingResultComment = 120
    }
}
