// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;

namespace ExamsBot.Services.Foundations.LoginCodes
{
    public enum LoginCodeResult
    {
        Success = 0,
        Invalid,
        Blocked
    }

    /// <summary>
    /// One-time codes the bot gives an admin to sign in to the web panel.
    /// </summary>
    public interface ILoginCodeService
    {
        // Issues a fresh code for the user; any earlier code of theirs stops working.
        string IssueCode(Guid userId);

        // clientKey identifies who is trying (their IP address), so guessing can be slowed down.
        LoginCodeResult RedeemCode(string code, string clientKey, out Guid userId);
    }
}
