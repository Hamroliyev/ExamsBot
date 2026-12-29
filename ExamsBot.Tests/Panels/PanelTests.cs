// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Services.Foundations.LoginCodes;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Tests.Flows;
using Telegram.Bot.Types.ReplyMarkups;
using Xunit;

namespace ExamsBot.Tests.Panels
{
    public class PanelTests
    {
        private const long Teacher = 2002;
        private const long Sardor = 3003;
        private const long Sevara = 3004;
        private const long Parent = 5005;

        [Theory]
        [InlineData("/")]
        [InlineData("/users")]
        [InlineData("/groups")]
        [InlineData("/exams")]
        [InlineData("/payments")]
        [InlineData("/payments?handler=Csv")]
        [InlineData("/appeals")]
        public async Task ShouldSendAnonymousVisitorToSignIn(string url)
        {
            using var factory = new PanelFactory();
            PanelClient client = factory.CreatePanelClient(followRedirects: false);

            HttpResponseMessage response = await client.GetResponseAsync(url);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/login", response.Headers.Location.PathAndQuery);
        }

        [Fact]
        public async Task ShouldRefuseFormPostsFromAnonymousVisitor()
        {
            using var factory = new PanelFactory();
            PanelClient client = factory.CreatePanelClient(followRedirects: false);

            // The token comes from the sign-in page; the post itself goes to a protected page
            HttpResponseMessage response = await client.PostFormForResponseAsync(
                "/login",
                "/payments?handler=Delete",
                ("paymentId", Guid.NewGuid().ToString()));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/login", response.Headers.Location.PathAndQuery);
        }

        [Fact]
        public async Task ShouldSignInWithCodeFromBotOnlyOnce()
        {
            using var factory = new PanelFactory();
            string code = await factory.RequestLoginCodeAsync();
            PanelClient client = factory.CreatePanelClient();

            string home = await client.PostFormAsync("/login", "/login", ("code", code));
            Assert.Contains("Bosh sahifa", home);
            Assert.Contains("Aziz Adminov", home);

            // Signing out ends the session
            string afterLogout = await client.PostFormAsync("/", "/logout");
            Assert.Contains("Kirish kodi", afterLogout);
            Assert.Contains("Kirish kodi", await client.GetAsync("/users"));

            // The used code does not work again, for this or any other browser
            string secondTry = await client.PostFormAsync("/login", "/login", ("code", code));
            Assert.Contains("Kod noto'g'ri yoki eskirgan", secondTry);

            string otherBrowser = await factory.CreatePanelClient().PostFormAsync("/login", "/login", ("code", code));
            Assert.Contains("Kod noto'g'ri yoki eskirgan", otherBrowser);
        }

        [Fact]
        public async Task ShouldBlockSignInAfterTooManyWrongCodes()
        {
            using var factory = new PanelFactory();
            string code = await factory.RequestLoginCodeAsync();
            PanelClient client = factory.CreatePanelClient();

            for (int attempt = 0; attempt < LoginCodeService.MaxFailedAttempts; attempt++)
            {
                string page = await client.PostFormAsync("/login", "/login", ("code", "00000000"));
                Assert.Contains("Kod noto'g'ri yoki eskirgan", page);
            }

            // Now even the right code is refused, so guessing cannot go on
            string blocked = await client.PostFormAsync("/login", "/login", ("code", code));
            Assert.Contains("Juda ko'p noto'g'ri urinish", blocked);
        }

        [Fact]
        public async Task ShouldNotGiveSignInCodeToNonAdmins()
        {
            using var factory = new PanelFactory();
            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");

            List<SentMessage> replies = await factory.SendTextAsync(Sardor, BotTexts.WebPanelButton);

            Assert.Equal(BotTexts.UnknownCommand, replies.Single().Text);
        }

        [Fact]
        public async Task ShouldReturnNotFoundForUnknownIds()
        {
            using var factory = new PanelFactory();
            PanelClient client = await factory.CreateSignedInClientAsync();

            foreach (string url in new[] { "/groups/", "/exams/", "/appeals/" })
            {
                HttpResponseMessage response = await client.GetResponseAsync(url + Guid.NewGuid());
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            }
        }

        [Fact]
        public async Task ShouldServeStylesheetWithoutSignIn()
        {
            using var factory = new PanelFactory();
            PanelClient client = factory.CreatePanelClient(followRedirects: false);

            HttpResponseMessage response = await client.GetResponseAsync("/css/site.css");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task ShouldShowLogoOnSignInPageAndInTopBar()
        {
            using var factory = new PanelFactory();
            PanelClient anonymous = factory.CreatePanelClient(followRedirects: false);

            // The sign-in page needs the logo before anyone is signed in
            HttpResponseMessage logo = await anonymous.GetResponseAsync("/img/logo.svg");
            Assert.Equal(HttpStatusCode.OK, logo.StatusCode);
            Assert.Equal("image/svg+xml", logo.Content.Headers.ContentType.MediaType);
            Assert.Contains(@"class=""login-logo""", await anonymous.GetAsync("/login"));

            PanelClient client = await factory.CreateSignedInClientAsync();
            Assert.Matches(@"<a class=""brand"" href=""/""><img src=""/img/logo\.svg""", await client.GetAsync("/"));
        }

        [Fact]
        public async Task ShouldHighlightDashboardCardsOnlyWhenSomethingWaits()
        {
            using var factory = new PanelFactory();
            PanelClient client = await factory.CreateSignedInClientAsync();

            Assert.DoesNotContain("card-attention", await client.GetAsync("/"));

            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");
            await factory.SendTextAsync(Sardor, BotTexts.EnrollButton);
            await factory.SendTextAsync(Sardor, "Fizika");

            Assert.Matches(@"class=""card card-attention"" href=""/leads\?status=New""", await client.GetAsync("/"));
        }

        [Fact]
        public async Task ShouldShowAndManageTheWholeCenter()
        {
            using var factory = new PanelFactory();
            PanelClient client = await factory.CreateSignedInClientAsync();
            await factory.RegisterAsync(Teacher, "+998902000002", "Nodira Teacherova");
            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");
            await factory.RegisterAsync(Sevara, "+998903000004", "Sevara Studentova");
            await factory.RegisterAsync(Parent, "+998905000005", "Dilnoza Parentova", BotTexts.RoleParentButton);

            // --- Users: search, and promote the teacher from the panel
            string users = await client.GetAsync("/users?q=sardor");
            Assert.Contains("Sardor Studentov", users);
            Assert.DoesNotContain("Sevara Studentova", users);

            users = await client.GetAsync("/users?q=90 200");
            Assert.Contains("Nodira Teacherova", users);
            Assert.DoesNotContain("Sardor Studentov", users);
            string teacherId = Regex.Match(users, @"name=""userId"" value=""([0-9a-f-]{36})""").Groups[1].Value;

            factory.TakeSentMessages();

            string afterRole = await client.PostFormAsync(
                "/users",
                "/users?handler=Role",
                ("userId", teacherId),
                ("newRole", "Teacher"));

            Assert.Contains("Rol o'zgartirildi", afterRole);
            SentMessage roleNotice = Assert.Single(factory.TakeSentMessages());
            Assert.Equal(Teacher, roleNotice.ChatId);
            Assert.Contains("o'qituvchi", roleNotice.Text);

            // A made-up role is refused and leaves the user as they were
            string afterBadRole = await client.PostFormAsync(
                "/users",
                "/users?handler=Role",
                ("userId", teacherId),
                ("newRole", "99"));

            Assert.Contains("Rolni o'zgartirib bo'lmadi", afterBadRole);
            Assert.Empty(factory.TakeSentMessages());
            Assert.Contains("Nodira Teacherova", await client.GetAsync("/users?role=Teacher"));

            // An admin's role cannot be changed, even with a hand-made request
            string adminRow = await client.GetAsync("/users?role=Admin");
            Assert.Contains("Aziz Adminov", adminRow);
            Assert.DoesNotContain(@"name=""userId""", adminRow);

            // --- The center gets some life through the bot
            await SeedCenterActivityAsync(factory);

            // --- Dashboard
            string home = await client.GetAsync("/");
            Assert.Matches(@"O'quvchilar\s*</div>\s*<div class=""value"">2<", home);
            Assert.Matches(@"Javob kutayotgan murojaatlar\s*</div>\s*<div class=""value"">1<", home);

            // --- Groups: list, detail with attendance, and the monthly fee
            string groups = await client.GetAsync("/groups");
            Assert.Contains("Nodira Teacherova", groups);
            string groupUrl = "/groups/" + Regex.Match(groups, @"href=""/groups/([0-9a-f-]{36})""").Groups[1].Value;

            string group = await client.GetAsync(groupUrl);
            Assert.Contains("Sardor Studentov", group);
            Assert.Contains("Sevara Studentova", group);
            Assert.Contains(@"class=""absent""", group);
            Assert.Contains(@"class=""present""", group);
            Assert.Contains("belgilanmagan", group);

            string afterBadFee = await client.PostFormAsync(groupUrl, groupUrl + "?handler=Fee", ("monthlyFee", "ko'p"));
            Assert.Contains("Summa noto'g'ri", afterBadFee);

            string afterFee = await client.PostFormAsync(groupUrl, groupUrl + "?handler=Fee", ("monthlyFee", "400 000"));
            Assert.Contains("Oylik to'lov saqlandi", afterFee);
            Assert.Contains("400 000 so'm", afterFee);

            // --- Payments: record one, see the debt change, then delete it
            string payments = await client.GetAsync("/payments");
            Assert.Contains("Kutilgan", payments);
            Assert.Contains("800 000 so'm", payments);
            string target = Regex.Match(payments, @"<option value=""([0-9a-f-]{36}\|[0-9a-f-]{36})"">9-A — Sardor").Groups[1].Value;
            Assert.NotEqual(string.Empty, target);

            factory.TakeSentMessages();

            string afterPayment = await client.PostFormAsync(
                "/payments",
                "/payments?handler=Add",
                ("target", target),
                ("amount", "150000"));

            Assert.Contains("To'lov qayd qilindi", afterPayment);
            Assert.Contains("9-A — Sardor Studentov (qarz: 250 000 so'm)", afterPayment);

            List<SentMessage> paymentNotices = factory.TakeSentMessages();
            Assert.Contains(paymentNotices, m => m.ChatId == Sardor && m.Text.Contains("Qolgan qarz: 250 000 so'm"));
            Assert.Contains(paymentNotices, m => m.ChatId == Parent && m.Text.Contains("150 000 so'm"));

            string afterBadPayment = await client.PostFormAsync(
                "/payments",
                "/payments?handler=Add",
                ("target", target),
                ("amount", "0"));

            Assert.Contains("To'lovni kiritib bo'lmadi", afterBadPayment);

            // CSV download
            HttpResponseMessage csvResponse = await client.GetResponseAsync("/payments?handler=Csv");
            Assert.Equal("text/csv", csvResponse.Content.Headers.ContentType.MediaType);
            string csv = Encoding.UTF8.GetString(await csvResponse.Content.ReadAsByteArrayAsync());
            Assert.Contains("Guruh;O'quvchi;Telefon;Oylik to'lov;To'langan;Qarz", csv);
            Assert.Contains("9-A;Sardor Studentov;'+998903000003;400000;150000;250000", csv);

            string paymentId = Regex.Match(afterPayment, @"name=""paymentId"" value=""([0-9a-f-]{36})""").Groups[1].Value;

            string afterDelete = await client.PostFormAsync(
                "/payments",
                "/payments?handler=Delete",
                ("paymentId", paymentId));

            Assert.Contains("To'lov yozuvi o'chirildi", afterDelete);
            Assert.Contains("9-A — Sardor Studentov (qarz: 400 000 so'm)", afterDelete);

            string deleteAgain = await client.PostFormAsync(
                "/payments",
                "/payments?handler=Delete",
                ("paymentId", paymentId));

            Assert.Contains("To'lov yozuvi topilmadi", deleteAgain);

            // --- Exams: list, ranking with mistakes, CSV
            string exams = await client.GetAsync("/exams");
            Assert.Contains("Algebra", exams);
            string examUrl = "/exams/" + Regex.Match(exams, @"href=""/exams/([0-9a-f-]{36})""").Groups[1].Value;

            string exam = await client.GetAsync(examUrl);
            Assert.Contains("Sardor Studentov", exam);
            Assert.Contains("4 / 5", exam);
            Assert.Contains("80%", exam);
            Assert.Contains("abcda", exam);

            HttpResponseMessage examCsv = await client.GetResponseAsync(examUrl + "?handler=Csv");
            Assert.Contains("1;Sardor Studentov;", Encoding.UTF8.GetString(await examCsv.Content.ReadAsByteArrayAsync()));

            // --- Appeals: open list, answer from the panel, cannot answer twice
            string appeals = await client.GetAsync("/appeals?status=Open");
            Assert.Contains("Dars jadvali qachon o'zgaradi?", appeals);
            string appealUrl = "/appeals/" + Regex.Match(appeals, @"href=""/appeals/([0-9a-f-]{36})""").Groups[1].Value;

            string appeal = await client.GetAsync(appealUrl);
            Assert.Contains("Sardor Studentov (o'quvchi)", appeal);

            factory.TakeSentMessages();

            string afterAnswer = await client.PostFormAsync(
                appealUrl,
                appealUrl + "?handler=Answer",
                ("answerText", "Dushanbadan boshlab."));

            Assert.Contains("Javob yuborildi", afterAnswer);
            Assert.Contains("Dushanbadan boshlab.", afterAnswer);
            Assert.Contains("Javob berilgan", afterAnswer);

            SentMessage answerNotice = Assert.Single(factory.TakeSentMessages());
            Assert.Equal(Sardor, answerNotice.ChatId);
            Assert.Contains("Dushanbadan boshlab.", answerNotice.Text);
            Assert.Contains("Aziz Adminov", answerNotice.Text);

            // The answered page no longer has a form, so the token comes from another page
            string answerAgain = await client.PostFormAsync(
                "/",
                appealUrl + "?handler=Answer",
                ("answerText", "Yana bir javob"));

            Assert.Contains("allaqachon ko'rib chiqilgan", answerAgain);
            Assert.Empty(factory.TakeSentMessages());

            Assert.DoesNotContain("Dars jadvali", await client.GetAsync("/appeals?status=Open"));
            Assert.Contains("Dars jadvali", await client.GetAsync("/appeals?status=Answered"));
        }

        // Teacher makes a group, both students join, the parent links to Sardor, an exam is taken,
        // attendance is marked (Sardor absent) and Sardor writes to the administration.
        private static async Task SeedCenterActivityAsync(PanelFactory factory)
        {
            await factory.SendTextAsync(Teacher, BotTexts.CreateGroupButton);
            string joinCode = Code((await factory.SendTextAsync(Teacher, "9-A")).Single().Text, 6);

            foreach (long student in new[] { Sardor, Sevara })
            {
                await factory.SendTextAsync(student, BotTexts.JoinGroupButton);
                await factory.SendTextAsync(student, joinCode);
            }

            string childCode = Code((await factory.SendTextAsync(Sardor, BotTexts.ParentCodeButton)).Single().Text, 8);
            await factory.SendTextAsync(Parent, BotTexts.AddChildButton);
            await factory.SendTextAsync(Parent, childCode);

            await factory.SendTextAsync(Teacher, BotTexts.CreateExamButton);
            await factory.SendTextAsync(Teacher, "Algebra");
            List<SentMessage> replies = await factory.SendTextAsync(Teacher, "abcda");
            replies = await factory.PressAsync(Teacher, InlineButtons(replies.Single())[0].CallbackData);
            string testKey = Code(replies.Single(m => m.ChatId == Teacher).Text, 6);

            await factory.SendTextAsync(Sardor, BotTexts.SubmitAnswersButton);
            await factory.SendTextAsync(Sardor, testKey);
            await factory.SubmitAnswersAsync(Sardor, "abcdb");

            replies = await factory.SendTextAsync(Teacher, BotTexts.AttendanceButton);
            replies = await factory.PressAsync(Teacher, InlineButtons(replies.Single())[0].CallbackData);
            List<InlineKeyboardButton> sheet = InlineButtons(replies.Single());
            await factory.PressAsync(Teacher, sheet[0].CallbackData);
            await factory.PressAsync(Teacher, sheet.Last().CallbackData);

            // Sardor's teacher is offered too; he picks the administration
            replies = await factory.SendTextAsync(Sardor, BotTexts.WriteAppealButton);
            await factory.PressAsync(Sardor, InlineButtons(replies.Single())[0].CallbackData);
            await factory.SendTextAsync(Sardor, "Dars jadvali qachon o'zgaradi?");
        }

        private static string Code(string text, int digits)
        {
            Match match = Regex.Match(text, $@"\b\d{{{digits}}}\b");
            Assert.True(match.Success, $"No {digits}-digit code in: {text}");

            return match.Value;
        }

        private static List<InlineKeyboardButton> InlineButtons(SentMessage message)
        {
            var keyboard = Assert.IsType<InlineKeyboardMarkup>(message.ReplyMarkup);

            return keyboard.InlineKeyboard.SelectMany(row => row).ToList();
        }
    }
}
