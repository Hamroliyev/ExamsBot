// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Xeptions;

namespace ExamsBot.Models.CenterSettings.Exceptions
{
    public class CenterSettingDependencyException : Xeption
    {
        public CenterSettingDependencyException(Xeption innerException)
            : base(message: "CenterSetting dependency error occurred, contact support.", innerException)
        { }
    }
}
