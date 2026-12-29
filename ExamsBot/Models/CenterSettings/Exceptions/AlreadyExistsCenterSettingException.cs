// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.CenterSettings.Exceptions
{
    public class AlreadyExistsCenterSettingException : Xeption
    {
        public AlreadyExistsCenterSettingException(Exception innerException)
            : base(message: "The same center setting already exists.", innerException)
        { }
    }
}
