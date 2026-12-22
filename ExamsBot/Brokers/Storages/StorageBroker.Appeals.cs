// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Appeals;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<Appeal> Appeals { get; set; }

        public async ValueTask<Appeal> InsertAppealAsync(Appeal appeal) =>
            await InsertAsync(appeal);

        public IQueryable<Appeal> SelectAllAppeals() =>
            SelectAll<Appeal>();

        public async ValueTask<Appeal> SelectAppealByIdAsync(Guid appealId) =>
            await SelectAsync<Appeal>(appealId);

        public async ValueTask<Appeal> UpdateAppealAsync(Appeal appeal) =>
            await UpdateAsync(appeal);

        public async ValueTask<Appeal> DeleteAppealAsync(Appeal appeal) =>
            await DeleteAsync(appeal);
    }
}
