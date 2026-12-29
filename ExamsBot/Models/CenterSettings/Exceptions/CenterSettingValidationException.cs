// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.CenterSettings.Exceptions
{
    public class CenterSettingValidationException : Xeption
    {
        public CenterSettingValidationException(Exception innerException)
            : base(message: "Invalid center setting input, fix the errors and try again.", innerException)
        { }
    }
}
