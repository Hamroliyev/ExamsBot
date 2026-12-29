// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.CenterSettings.Exceptions
{
    public class FailedCenterSettingServiceException : Xeption
    {
        public FailedCenterSettingServiceException(Exception innerException)
            : base(message: "Failed center setting service error occurred, contact support.", innerException)
        { }
    }
}
