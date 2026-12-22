// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Leads;

namespace ExamsBot.Services.Processings.Leads
{
    public interface ILeadProcessingService
    {
        ValueTask<Lead> CreateLeadAsync(
            string fullName,
            string phoneNumber,
            string interest,
            LeadSource source,
            Guid? telegramUserId);

        IQueryable<Lead> RetrieveAllLeads();

        // The bot user's lead that is still being worked on (new or contacted), if any
        ValueTask<Lead> RetrieveOpenLeadByTelegramUserIdAsync(Guid telegramUserId);

        // Returns false when there is no such lead
        ValueTask<bool> UpdateLeadAsync(Guid leadId, LeadStatus status, string note, Guid handledById);
    }
}
