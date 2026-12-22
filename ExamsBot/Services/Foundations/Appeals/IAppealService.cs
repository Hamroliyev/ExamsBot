// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Appeals;

namespace ExamsBot.Services.Foundations.Appeals
{
    public interface IAppealService
    {
        ValueTask<Appeal> AddAppealAsync(Appeal appeal);
        IQueryable<Appeal> RetrieveAllAppeals();
        ValueTask<Appeal> RetrieveAppealByIdAsync(Guid appealId);
        ValueTask<Appeal> ModifyAppealAsync(Appeal appeal);
        ValueTask<Appeal> RemoveAppealAsync(Appeal appeal);
    }
}
