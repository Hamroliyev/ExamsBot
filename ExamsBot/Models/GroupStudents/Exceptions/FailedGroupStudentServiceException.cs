// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.GroupStudents.Exceptions
{
    public class FailedGroupStudentServiceException : Xeption
    {
        public FailedGroupStudentServiceException(Exception innerException)
            : base(message: "Failed group student service error occurred, contact support.", innerException)
        { }
    }
}
