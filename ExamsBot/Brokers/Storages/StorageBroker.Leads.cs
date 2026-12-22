// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Leads;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Brokers.Storages
{
    public partial class StorageBroker
    {
        public DbSet<Lead> Leads { get; set; }

        public async ValueTask<Lead> InsertLeadAsync(Lead lead) =>
            await InsertAsync(lead);

        public IQueryable<Lead> SelectAllLeads() =>
            SelectAll<Lead>();

        public async ValueTask<Lead> SelectLeadByIdAsync(Guid leadId) =>
            await SelectAsync<Lead>(leadId);

        public async ValueTask<Lead> UpdateLeadAsync(Lead lead) =>
            await UpdateAsync(lead);

        public async ValueTask<Lead> DeleteLeadAsync(Lead lead) =>
            await DeleteAsync(lead);
    }
}
