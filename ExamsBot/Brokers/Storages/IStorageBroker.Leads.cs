// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Leads;

namespace ExamsBot.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        ValueTask<Lead> InsertLeadAsync(Lead lead);
        IQueryable<Lead> SelectAllLeads();
        ValueTask<Lead> SelectLeadByIdAsync(Guid leadId);
        ValueTask<Lead> UpdateLeadAsync(Lead lead);
        ValueTask<Lead> DeleteLeadAsync(Lead lead);
    }
}
