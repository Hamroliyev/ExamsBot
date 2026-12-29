// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Tests.Flows;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Panels
{
    public class UserPageTests
    {
        private const long Teacher = 2002;
        private const long Sardor = 3003;
        private const long Parent = 5005;

        [Fact]
        public async Task ShouldShowEverythingAboutOnePersonOnOnePage()
        {
            using var factory = new PanelFactory();
            PanelClient client = await factory.CreateSignedInClientAsync();
            await SeedAsync(factory, client);

            // The student: group with this month's payment, attendance, results, parent, appeals
            string student = await client.GetAsync(await UserUrlAsync(client, "sardor"));
            Assert.Contains("<h1>Sardor Studentov</h1>", student);
            Assert.Contains("+998903000003", student);
            Assert.Contains("9-A", student);
            Assert.Contains("Nodira Teacherova", student);
            Assert.Contains("400 000 so'm", student);
            Assert.Contains("Algebra", student);
            Assert.Contains("4 / 5", student);
            Assert.Contains("Kelmagan kunlari", student);
            Assert.Contains("Dilnoza Parentova", student);
            Assert.Contains("Dars jadvali qachon o'zgaradi?", student);

            // The parent: their child, and none of the student-only sections
            string parent = await client.GetAsync(await UserUrlAsync(client, "dilnoza"));
            Assert.Contains("Farzandlari", parent);
            Assert.Contains("Sardor Studentov", parent);
            Assert.DoesNotContain("Test natijalari", parent);
            Assert.DoesNotContain("Guruhlari va to'lov", parent);

            // The teacher: the groups they teach
            string teacher = await client.GetAsync(await UserUrlAsync(client, "nodira"));
            Assert.Contains("Dars beradigan guruhlari", teacher);
            Assert.Contains("9-A", teacher);

            // Names in other pages lead here
            string groupUrl = "/groups/" + Regex.Match(await client.GetAsync("/groups"), @"href=""/groups/([0-9a-f-]{36})""").Groups[1].Value;
            Assert.Matches(@"href=""/users/[0-9a-f-]{36}"">Sardor Studentov</a>", await client.GetAsync(groupUrl));
            Assert.Matches(@"href=""/users/[0-9a-f-]{36}"">Sardor Studentov</a>", await client.GetAsync("/payments"));
        }

        [Fact]
        public async Task ShouldSayWhenThereIsNothingElseToShow()
        {
            using var factory = new PanelFactory();
            PanelClient client = await factory.CreateSignedInClientAsync();
            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");

            string page = await client.GetAsync(await UserUrlAsync(client, "sardor"));

            Assert.Contains("hali boshqa ma'lumot yo'q", page);
        }

        [Fact]
        public async Task ShouldReturnNotFoundForUnknownPersonAndRequireSignIn()
        {
            using var factory = new PanelFactory();
            PanelClient anonymous = factory.CreatePanelClient(followRedirects: false);
            string url = "/users/" + Guid.NewGuid();

            Assert.Equal(HttpStatusCode.Redirect, (await anonymous.GetResponseAsync(url)).StatusCode);

            PanelClient client = await factory.CreateSignedInClientAsync();
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetResponseAsync(url)).StatusCode);
        }

        private static async Task<string> UserUrlAsync(PanelClient client, string search)
        {
            string users = await client.GetAsync("/users?q=" + search);
            Match link = Regex.Match(users, @"href=""(/users/[0-9a-f-]{36})""");
            Assert.True(link.Success, $"No user link for '{search}'");

            return link.Groups[1].Value;
        }

        // A teacher with group 9-A (fee 400 000), Sardor in it with a parent, one exam answered
        // (4 of 5), today's attendance with Sardor absent, and an appeal from Sardor.
        private static async Task SeedAsync(PanelFactory factory, PanelClient client)
        {
            await factory.RegisterAsync(Teacher, "+998902000002", "Nodira Teacherova");
            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");

            await factory.SendTextAsync(PanelFactory.Admin, BotTexts.AssignTeacherButton);
            await factory.SendTextAsync(PanelFactory.Admin, "+998902000002");

            await factory.SendTextAsync(Teacher, BotTexts.CreateGroupButton);
            string joinCode = Regex.Match((await factory.SendTextAsync(Teacher, "9-A")).Single().Text, @"\b\d{6}\b").Value;
            await factory.SendTextAsync(Sardor, "/start g_" + joinCode);

            string parentCode = Regex.Match((await factory.SendTextAsync(Sardor, BotTexts.ParentCodeButton)).Single().Text, @"\b\d{8}\b").Value;
            await factory.SendTextAsync(Parent, "/start p_" + parentCode);
            await factory.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", roleButton: null);

            string groupUrl = "/groups/" + Regex.Match(await client.GetAsync("/groups"), @"href=""/groups/([0-9a-f-]{36})""").Groups[1].Value;
            await client.PostFormAsync(groupUrl, groupUrl + "?handler=Fee", ("monthlyFee", "400000"));

            await factory.SendTextAsync(Teacher, BotTexts.CreateExamButton);
            await factory.SendTextAsync(Teacher, "Algebra");
            List<SentMessage> replies = await factory.SendTextAsync(Teacher, "abcda");
            replies = await factory.PressAsync(Teacher, InlineButtons(replies.Single())[0].CallbackData);
            await factory.PressAsync(Sardor, InlineButtons(replies.Single(m => m.ChatId == Sardor)).Single().CallbackData);
            await factory.SubmitAnswersAsync(Sardor, "abcdb");

            replies = await factory.SendTextAsync(Teacher, BotTexts.AttendanceButton);
            replies = await factory.PressAsync(Teacher, InlineButtons(replies.Single())[0].CallbackData);
            List<InlineKeyboardButton> sheet = InlineButtons(replies.Single());
            await factory.PressAsync(Teacher, sheet[0].CallbackData);
            await factory.PressAsync(Teacher, sheet.Last().CallbackData);

            replies = await factory.SendTextAsync(Sardor, BotTexts.WriteAppealButton);
            await factory.PressAsync(Sardor, InlineButtons(replies.Single())[0].CallbackData);
            await factory.SendTextAsync(Sardor, "Dars jadvali qachon o'zgaradi?");
        }

        private static List<InlineKeyboardButton> InlineButtons(SentMessage message)
        {
            var keyboard = Assert.IsType<InlineKeyboardMarkup>(message.ReplyMarkup);

            return keyboard.InlineKeyboard.SelectMany(row => row).ToList();
        }
    }
}
