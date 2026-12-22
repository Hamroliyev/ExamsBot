// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Appeals;

namespace ExamsBot.Services.Processings.Appeals
{
    public interface IAppealProcessingService
    {
        ValueTask<Appeal> CreateAppealAsync(Guid authorId, Guid? recipientId, string text);
        IQueryable<Appeal> RetrieveAllAppeals();
        ValueTask<Appeal> RetrieveAppealByIdAsync(Guid appealId);
        ValueTask<List<Appeal>> RetrieveRecentAppealsByAuthorIdAsync(Guid authorId, int count);

        // recipientId: null lists every open appeal (for admins),
        // otherwise only the ones addressed to that teacher.
        ValueTask<List<Appeal>> RetrieveOpenAppealsAsync(Guid? recipientId, int count);

        ValueTask<Appeal> AnswerAppealAsync(Appeal appeal, Guid answeredById, string answerText);
        ValueTask<Appeal> CloseAppealAsync(Appeal appeal, Guid closedById);
    }
}
