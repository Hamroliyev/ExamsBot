// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Appeals;

namespace ExamsBot.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<Appeal> InsertAppealAsync(Appeal appeal);
        IQueryable<Appeal> SelectAllAppeals();
        ValueTask<Appeal> SelectAppealByIdAsync(Guid appealId);
        ValueTask<Appeal> UpdateAppealAsync(Appeal appeal);
        ValueTask<Appeal> DeleteAppealAsync(Appeal appeal);
    }
}
