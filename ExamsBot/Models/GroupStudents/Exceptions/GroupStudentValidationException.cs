// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.GroupStudents.Exceptions
{
    public class GroupStudentValidationException : Xeption
    {
        public GroupStudentValidationException(Exception innerException)
            : base(message: "Invalid group student input, fix the errors and try again.", innerException)
        { }
    }
}
