// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExamsBot.Services.Orchestrations.Telegrams;
using ExamsBot.Tests.Flows;
using Xunit;

namespace ExamsBot.Tests.Panels
{
    public class GroupPanelTests
    {
        private const long Teacher = 2002;
        private const long Sardor = 3003;

        [Fact]
        public async Task ShouldManageGroupsInPanel()
        {
            using var factory = new PanelFactory();
            PanelClient client = await factory.CreateSignedInClientAsync();
            await factory.RegisterAsync(Teacher, "+998902000002", "Nodira Teacherova");
            await factory.RegisterAsync(Sardor, "+998903000003", "Sardor Studentov");
            await factory.SendTextAsync(PanelFactory.Admin, BotTexts.AssignTeacherButton);
            await factory.SendTextAsync(PanelFactory.Admin, "+998902000002");

            // Only teachers and admins are offered as a group's teacher
            string groups = await client.GetAsync("/groups");
            string adminId = OptionValue(groups, "Aziz Adminov");
            string teacherId = OptionValue(groups, "Nodira Teacherova");
            Assert.DoesNotContain("Sardor Studentov", groups);

            // A group needs a name
            string page = await client.PostFormAsync("/groups", "/groups?handler=Create", ("name", "  "), ("teacherId", adminId));
            Assert.Contains("Guruhni yaratib bo'lmadi", page);

            // ...and a real teacher: a student's id is refused
            string studentId = Regex.Match(await client.GetAsync("/users?q=sardor"), @"href=""/users/([0-9a-f-]{36})""").Groups[1].Value;
            page = await client.PostFormAsync("/groups", "/groups?handler=Create", ("name", "9-A"), ("teacherId", studentId));
            Assert.Contains("Guruhni yaratib bo'lmadi", page);

            // Creating opens the new group's page
            page = await client.PostFormAsync("/groups", "/groups?handler=Create", ("name", "9-A"), ("teacherId", adminId));
            Assert.Contains("Guruh yaratildi", page);
            Assert.Contains("<h1>9-A</h1>", page);

            string groupUrl = "/groups/" + Regex.Match(await client.GetAsync("/groups"), @"href=""/groups/([0-9a-f-]{36})""").Groups[1].Value;

            // Rename
            page = await client.PostFormAsync(groupUrl, groupUrl + "?handler=Rename", ("name", "9-A algebra"));
            Assert.Contains("<h1>9-A algebra</h1>", page);

            page = await client.PostFormAsync(groupUrl, groupUrl + "?handler=Rename", ("name", new string('x', 101)));
            Assert.Contains("Nomni o'zgartirib bo'lmadi", page);

            // Add a student: they are told in the bot and disappear from the "add" list
            Assert.Equal(studentId, OptionValue(await client.GetAsync(groupUrl), "Sardor Studentov"));
            factory.TakeSentMessages();

            page = await client.PostFormAsync(groupUrl, groupUrl + "?handler=AddStudent", ("studentId", studentId));
            Assert.Contains("O'quvchi guruhga qo'shildi", page);
            Assert.Matches(@"href=""/users/[0-9a-f-]{36}"">Sardor Studentov</a>", page);
            Assert.DoesNotMatch(@"<option value=""[0-9a-f-]{36}"">Sardor Studentov", page);

            SentMessage joined = Assert.Single(factory.TakeSentMessages());
            Assert.Equal(Sardor, joined.ChatId);
            Assert.Equal(BotTexts.JoinedGroup("9-A algebra"), joined.Text);

            page = await client.PostFormAsync(groupUrl, groupUrl + "?handler=AddStudent", ("studentId", studentId));
            Assert.Contains("O'quvchini qo'shib bo'lmadi", page);

            // Hand the group to the teacher: it shows up in her bot menu
            page = await client.PostFormAsync(groupUrl, groupUrl + "?handler=Teacher", ("teacherId", teacherId));
            Assert.Contains("O'qituvchi o'zgartirildi", page);
            SentMessage assigned = Assert.Single(factory.TakeSentMessages());
            Assert.Equal(Teacher, assigned.ChatId);
            Assert.Equal(BotTexts.GroupAssignedToYou("9-A algebra"), assigned.Text);

            List<SentMessage> replies = await factory.SendTextAsync(Teacher, BotTexts.MyGroupsButton);
            Assert.Equal(BotTexts.ChooseGroup, replies.Single().Text);

            page = await client.PostFormAsync(groupUrl, groupUrl + "?handler=Teacher", ("teacherId", studentId));
            Assert.Contains("O'qituvchini o'zgartirib bo'lmadi", page);

            // Remove the student
            factory.TakeSentMessages();
            page = await client.PostFormAsync(groupUrl, groupUrl + "?handler=RemoveStudent", ("studentId", studentId));
            Assert.Contains("O'quvchi guruhdan chiqarildi", page);
            Assert.Contains("Bu guruhda hali o'quvchi yo'q", page);
            Assert.Equal(BotTexts.YouWereRemovedFromGroup("9-A algebra"), Assert.Single(factory.TakeSentMessages()).Text);

            page = await client.PostFormAsync(groupUrl, groupUrl + "?handler=RemoveStudent", ("studentId", studentId));
            Assert.Contains("O'quvchini chiqarib bo'lmadi", page);
        }

        // The value of the <option> whose text starts with the given name
        private static string OptionValue(string page, string name)
        {
            Match option = Regex.Match(page, $@"<option value=""([0-9a-f-]{{36}})""[^>]*>{Regex.Escape(name)}");
            Assert.True(option.Success, $"No option for '{name}'");

            return option.Groups[1].Value;
        }
    }
}
