// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.TelegramUsers.Exceptions
{
    public class NullParentStudentRelationshipException : Xeption
    {
        public NullParentStudentRelationshipException()
            : base(message: "The parent-student relationship is null.")
        { }
    }
}
