// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.GroupStudents.Exceptions
{
    public class FailedGroupStudentStorageException : Xeption
    {
        public FailedGroupStudentStorageException(Exception innerException)
            : base(message: "Failed group student storage error occurred, contact support.", innerException)
        { }
    }
}
