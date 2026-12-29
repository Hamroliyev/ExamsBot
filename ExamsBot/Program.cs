// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Brokers.Telegrams;
using ExamsBot.Models.TelegramUserMessages;
using ExamsBot.Pages;
using ExamsBot.Services.Foundations.Appeals;
using ExamsBot.Services.Foundations.Attendances;
using ExamsBot.Services.Foundations.CenterSettings;
using ExamsBot.Services.Foundations.Exams;
using ExamsBot.Services.Foundations.Groups;
using ExamsBot.Services.Foundations.Leads;
using ExamsBot.Services.Foundations.LoginCodes;
using ExamsBot.Services.Foundations.ParentStudentRelationships;
using ExamsBot.Services.Foundations.Payments;
using ExamsBot.Services.Foundations.GroupStudents;
using ExamsBot.Services.Foundations.Results;
using ExamsBot.Services.Foundations.StudentAssignments;
using ExamsBot.Services.Foundations.Telegrams;
using ExamsBot.Services.Foundations.TelegramUsers;
using ExamsBot.Services.Orchestrations.AdminPanels;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Services.Processings.Appeals;
using ExamsBot.Services.Processings.Attendances;
using ExamsBot.Services.Processings.CenterSettings;
using ExamsBot.Services.Processings.Exams;
using ExamsBot.Services.Processings.Groups;
using ExamsBot.Services.Processings.Leads;
using ExamsBot.Services.Processings.ParentStudentRelationships;
using ExamsBot.Services.Processings.Payments;
using ExamsBot.Services.Processings.Results;
using ExamsBot.Services.Processings.StudentAssignments;
using ExamsBot.Services.Processings.Telegrams;
using ExamsBot.Services.Schedulings;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

AddBrokers(builder);
AddFoundationServices(builder);
AddProcessingServices(builder);
AddOrchestrationServices(builder);
AddAdminPanel(builder);

var app = builder.Build();

MigrateDatabase(app);
RegisterEventListeners(app);
UseAdminPanel(app);

// Not awaited on purpose: the bot must start serving people even when Telegram is slow to answer this
_ = ConfigureBotProfileAsync(app);

await app.RunAsync();

static void AddBrokers(WebApplicationBuilder builder)
{
    // One storage broker (DbContext) per handled Telegram update
    builder.Services.AddScoped<StorageBroker>();

    builder.Services.AddScoped<IStorageBroker>(provider =>
        provider.GetRequiredService<StorageBroker>());

    builder.Services.AddSingleton<ITelegramBroker, TelegramBroker>();
    builder.Services.AddSingleton<IDateTimeBroker, DateTimeBroker>();
    builder.Services.AddSingleton<ILoggingBroker, LoggingBroker>();
}

static void AddFoundationServices(WebApplicationBuilder builder)
{
    builder.Services.AddSingleton<ITelegramService, TelegramService>();

    // In memory on purpose: sign-in codes must not outlive the process
    builder.Services.AddSingleton<ILoginCodeService, LoginCodeService>();
    builder.Services.AddScoped<ITelegramUserService, TelegramUserService>();
    builder.Services.AddScoped<IExamService, ExamService>();
    builder.Services.AddScoped<IResultService, ResultService>();
    builder.Services.AddScoped<IGroupService, GroupService>();
    builder.Services.AddScoped<IGroupStudentService, GroupStudentService>();
    builder.Services.AddScoped<IStudentAssignmentService, StudentAssignmentService>();
    builder.Services.AddScoped<IAppealService, AppealService>();
    builder.Services.AddScoped<IAttendanceService, AttendanceService>();
    builder.Services.AddScoped<IPaymentService, PaymentService>();
    builder.Services.AddScoped<ILeadService, LeadService>();
    builder.Services.AddScoped<ICenterSettingService, CenterSettingService>();

    builder.Services.AddScoped<
        IParentStudentRelationshipService,
        ParentStudentRelationshipService>();
}

static void AddProcessingServices(WebApplicationBuilder builder)
{
    builder.Services.AddScoped<ITelegramUserProcessingService, TelegramUserProcessingService>();
    builder.Services.AddScoped<IExamProcessingService, ExamProcessingService>();
    builder.Services.AddScoped<IResultProcessingService, ResultProcessingService>();
    builder.Services.AddScoped<IGroupProcessingService, GroupProcessingService>();
    builder.Services.AddScoped<IAppealProcessingService, AppealProcessingService>();
    builder.Services.AddScoped<IAttendanceProcessingService, AttendanceProcessingService>();
    builder.Services.AddScoped<IPaymentProcessingService, PaymentProcessingService>();
    builder.Services.AddScoped<ILeadProcessingService, LeadProcessingService>();

    builder.Services.AddScoped<
        ICenterSettingProcessingService,
        CenterSettingProcessingService>();

    builder.Services.AddScoped<
        IStudentAssignmentProcessingService,
        StudentAssignmentProcessingService>();

    builder.Services.AddScoped<
        IParentStudentRelationshipProcessingService,
        ParentStudentRelationshipProcessingService>();
}

static void AddOrchestrationServices(WebApplicationBuilder builder)
{
    builder.Services.AddScoped<
        ITelegramUserOrchestrationService,
        TelegramUserOrchestrationService>();

    builder.Services.AddScoped<
        IAdminPanelOrchestrationService,
        AdminPanelOrchestrationService>();

    builder.Services.AddHostedService<BotScheduler>();
}

// The web panel: Razor Pages behind a cookie that only a code from the bot can create.
static void AddAdminPanel(WebApplicationBuilder builder)
{
    builder.Services
        .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/login";
            options.AccessDeniedPath = "/login";
            options.ExpireTimeSpan = TimeSpan.FromHours(12);
            options.SlidingExpiration = true;
            options.Cookie.Name = "examsbot.panel";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Events.OnValidatePrincipal = AdminPanelAuthentication.ValidateAsync;
        });

    builder.Services.AddAuthorization();

    builder.Services.AddRazorPages(options =>
    {
        // Every page needs a signed-in admin, except the sign-in page itself
        options.Conventions.AuthorizeFolder("/");
        options.Conventions.AllowAnonymousToPage("/Login");
    });
}

static void UseAdminPanel(WebApplication app)
{
    app.UseStaticFiles();
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapRazorPages();
}

static void MigrateDatabase(WebApplication app)
{
    using IServiceScope scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<StorageBroker>().Database.Migrate();
}

static void RegisterEventListeners(WebApplication app)
{
    ITelegramService telegramService =
        app.Services.GetRequiredService<ITelegramService>();

    ILoggingBroker loggingBroker =
        app.Services.GetRequiredService<ILoggingBroker>();

    telegramService.RegisterTelegramEventHandler(async telegramUserMessage =>
    {
        try
        {
            // Every update gets its own scope, so its own storage broker
            await using AsyncServiceScope scope = app.Services.CreateAsyncScope();

            await scope.ServiceProvider
                .GetRequiredService<ITelegramUserOrchestrationService>()
                .ProcessTelegramUserAsync(telegramUserMessage);
        }
        catch (Exception exception)
        {
            // A failed update must not stop the bot from receiving the next ones
            loggingBroker.LogError(exception);
            await TryReportErrorAsync(telegramService, loggingBroker, telegramUserMessage);
        }
    });
}

// The bot's description and "/" menu in Telegram. Not vital: if Telegram refuses,
// the bot still works, so a failure is only logged.
static async ValueTask ConfigureBotProfileAsync(WebApplication app)
{
    try
    {
        await app.Services.GetRequiredService<ITelegramService>().ConfigureBotProfileAsync(
            description: BotTexts.BotDescription,
            shortDescription: BotTexts.BotShortDescription,
            commands: new[]
            {
                ("start", BotTexts.StartCommandDescription),
                ("help", BotTexts.HelpCommandDescription),
                ("cancel", BotTexts.CancelCommandDescription)
            });
    }
    catch (Exception exception)
    {
        app.Services.GetRequiredService<ILoggingBroker>().LogError(exception);
    }
}

static async ValueTask TryReportErrorAsync(
    ITelegramService telegramService,
    ILoggingBroker loggingBroker,
    TelegramUserMessage telegramUserMessage)
{
    try
    {
        await telegramService.SendMessageAsync(
            userTelegramId: telegramUserMessage.ChatId,
            message: BotTexts.UnexpectedError);
    }
    catch (Exception exception)
    {
        loggingBroker.LogError(exception);
    }
}

// Lets the test project start the application in memory
public partial class Program
{
}
