// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

namespace ExamsBot.Models.Appeals
{
    public enum AppealStatus
    {
        Open = 0,      // Waiting for an answer
        Answered = 1,  // Answered by a teacher or admin
        Closed = 2     // Closed without an answer
    }
}
