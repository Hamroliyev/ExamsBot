// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExamsBot.Pages
{
    /// <summary>
    /// Base of every signed-in page of the panel.
    /// </summary>
    public abstract class AdminPageModel : PageModel
    {
        // Shown once at the top of the next page, after a redirect
        [TempData]
        public string Message { get; set; }

        [TempData]
        public string Error { get; set; }

        protected Guid AdminId =>
            AdminPanelAuthentication.TryGetAdminId(User, out Guid adminId) ? adminId : Guid.Empty;

        protected void Report(bool succeeded, string message, string error)
        {
            if (succeeded)
            {
                Message = message;
            }
            else
            {
                Error = error;
            }
        }
    }
}
