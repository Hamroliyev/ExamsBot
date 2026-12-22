// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Appeals;
using ExamsBot.Services.Foundations.Appeals;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.Appeals
{
    public class AppealProcessingService : IAppealProcessingService
    {
        private readonly IAppealService appealService;

        public AppealProcessingService(IAppealService appealService)
        {
            this.appealService = appealService;
        }

        public async ValueTask<Appeal> CreateAppealAsync(Guid authorId, Guid? recipientId, string text)
        {
            int lastNumber = await this.appealService.RetrieveAllAppeals()
                .MaxAsync(appeal => (int?)appeal.Number) ?? 0;

            var appeal = new Appeal
            {
                AppealId = Guid.NewGuid(),
                Number = lastNumber + 1,
                AuthorId = authorId,
                RecipientId = recipientId,
                Text = text,
                Status = AppealStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            return await this.appealService.AddAppealAsync(appeal);
        }

        public IQueryable<Appeal> RetrieveAllAppeals() =>
            this.appealService.RetrieveAllAppeals();

        public async ValueTask<Appeal> RetrieveAppealByIdAsync(Guid appealId) =>
            await this.appealService.RetrieveAllAppeals()
                .FirstOrDefaultAsync(appeal => appeal.AppealId == appealId);

        public async ValueTask<List<Appeal>> RetrieveRecentAppealsByAuthorIdAsync(Guid authorId, int count) =>
            await this.appealService.RetrieveAllAppeals()
                .Where(appeal => appeal.AuthorId == authorId)
                .OrderByDescending(appeal => appeal.Number)
                .Take(count)
                .ToListAsync();

        public async ValueTask<List<Appeal>> RetrieveOpenAppealsAsync(Guid? recipientId, int count)
        {
            IQueryable<Appeal> openAppeals = this.appealService.RetrieveAllAppeals()
                .Where(appeal => appeal.Status == AppealStatus.Open);

            if (recipientId is not null)
            {
                openAppeals = openAppeals.Where(appeal => appeal.RecipientId == recipientId);
            }

            // Oldest first, so people are answered in the order they wrote
            return await openAppeals
                .OrderBy(appeal => appeal.Number)
                .Take(count)
                .ToListAsync();
        }

        public async ValueTask<Appeal> AnswerAppealAsync(Appeal appeal, Guid answeredById, string answerText)
        {
            appeal.AnswerText = answerText;

            return await HandleAppealAsync(appeal, AppealStatus.Answered, answeredById);
        }

        public async ValueTask<Appeal> CloseAppealAsync(Appeal appeal, Guid closedById) =>
            await HandleAppealAsync(appeal, AppealStatus.Closed, closedById);

        private async ValueTask<Appeal> HandleAppealAsync(
            Appeal appeal,
            AppealStatus status,
            Guid handledById)
        {
            DateTime now = DateTime.UtcNow;
            appeal.Status = status;
            appeal.HandledById = handledById;
            appeal.HandledAt = now;
            appeal.UpdatedAt = now;

            return await this.appealService.ModifyAppealAsync(appeal);
        }
    }
}
