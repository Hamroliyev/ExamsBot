// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Security.Claims;
using System.Threading.Tasks;
using ExamsBot.Models.TelegramUsers;
using ExamsBot.Services.Orchestrations.AdminPanels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;

namespace ExamsBot.Pages
{
    public static class AdminPanelAuthentication
    {
        public static ClaimsPrincipal CreatePrincipal(TelegramUser admin)
        {
            var identity = new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                    new Claim(ClaimTypes.Name, admin.FullName)
                },
                CookieAuthenticationDefaults.AuthenticationScheme);

            return new ClaimsPrincipal(identity);
        }

        public static bool TryGetAdminId(ClaimsPrincipal principal, out Guid adminId) =>
            Guid.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out adminId);

        // Runs on every request: a cookie stops working as soon as its owner is no longer an admin.
        public static async Task ValidateAsync(CookieValidatePrincipalContext context)
        {
            IAdminPanelOrchestrationService adminPanelOrchestrationService =
                context.HttpContext.RequestServices
                    .GetRequiredService<IAdminPanelOrchestrationService>();

            bool isAdmin = TryGetAdminId(context.Principal, out Guid adminId)
                && await adminPanelOrchestrationService.RetrieveAdminAsync(adminId) is not null;

            if (!isAdmin)
            {
                context.RejectPrincipal();

                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }
    }
}
