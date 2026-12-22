// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Foundations.LoginCodes;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExamsBot.Pages
{
    public class LoginModel : PageModel
    {
        private const string InvalidCodeMessage =
            "Kod noto'g'ri yoki eskirgan. Botdan yangi kod oling.";

        private const string BlockedMessage =
            "Juda ko'p noto'g'ri urinish. Birozdan so'ng qayta urinib ko'ring.";

        private readonly ILoginCodeService loginCodeService;
        private readonly IAdminPanelOrchestrationService adminPanelOrchestrationService;

        public LoginModel(
            ILoginCodeService loginCodeService,
            IAdminPanelOrchestrationService adminPanelOrchestrationService)
        {
            this.loginCodeService = loginCodeService;
            this.adminPanelOrchestrationService = adminPanelOrchestrationService;
        }

        public string ErrorMessage { get; private set; }

        public IActionResult OnGet() =>
            User.Identity?.IsAuthenticated == true ? Redirect("/") : Page();

        public async Task<IActionResult> OnPostAsync(string code)
        {
            string clientKey = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            LoginCodeResult result =
                this.loginCodeService.RedeemCode(code, clientKey, out Guid userId);

            if (result == LoginCodeResult.Blocked)
            {
                ErrorMessage = BlockedMessage;

                return Page();
            }

            // The code proves who asked for it; being an admin is checked again here
            TelegramUser admin = result == LoginCodeResult.Success
                ? await this.adminPanelOrchestrationService.RetrieveAdminAsync(userId)
                : null;

            if (admin is null)
            {
                ErrorMessage = InvalidCodeMessage;

                return Page();
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                AdminPanelAuthentication.CreatePrincipal(admin),
                new AuthenticationProperties { IsPersistent = false });

            return Redirect("/");
        }
    }
}
