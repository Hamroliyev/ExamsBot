// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.CenterSettings.Exceptions
{
    public class CenterSettingServiceException : Xeption
    {
        public CenterSettingServiceException(Xeption innerException)
            : base(message: "CenterSetting service error occurred, contact support.", innerException)
        { }
    }
}
