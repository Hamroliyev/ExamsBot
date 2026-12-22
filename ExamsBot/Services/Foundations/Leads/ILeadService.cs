// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Leads;

namespace ExamsBot.Services.Foundations.Leads
{
    public interface ILeadService
    {
        ValueTask<Lead> AddLeadAsync(Lead lead);
        IQueryable<Lead> RetrieveAllLeads();
        ValueTask<Lead> RetrieveLeadByIdAsync(Guid leadId);
        ValueTask<Lead> ModifyLeadAsync(Lead lead);
        ValueTask<Lead> RemoveLeadAsync(Lead lead);
    }
}
