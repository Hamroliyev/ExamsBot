// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.GroupStudents.Exceptions
{
    public class GroupStudentServiceException : Xeption
    {
        public GroupStudentServiceException(Xeption innerException)
            : base(message: "GroupStudent service error occurred, contact support.", innerException)
        { }
    }
}
