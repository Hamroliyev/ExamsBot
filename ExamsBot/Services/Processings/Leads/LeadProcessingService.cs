// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Leads;
using ExamsBot.Services.Foundations.Leads;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.Leads
{
    public class LeadProcessingService : ILeadProcessingService
    {
        private readonly ILeadService leadService;

        public LeadProcessingService(ILeadService leadService)
        {
            this.leadService = leadService;
        }

        public async ValueTask<Lead> CreateLeadAsync(
            string fullName,
            string phoneNumber,
            string interest,
            LeadSource source,
            Guid? telegramUserId)
        {
            var lead = new Lead
            {
                LeadId = Guid.NewGuid(),
                FullName = fullName?.Trim(),
                PhoneNumber = phoneNumber?.Trim(),
                Interest = string.IsNullOrWhiteSpace(interest) ? null : interest.Trim(),
                Source = source,
                Status = LeadStatus.New,
                TelegramUserId = telegramUserId,
                CreatedAt = DateTime.UtcNow
            };

            return await this.leadService.AddLeadAsync(lead);
        }

        public IQueryable<Lead> RetrieveAllLeads() =>
            this.leadService.RetrieveAllLeads();

        public async ValueTask<Lead> RetrieveOpenLeadByTelegramUserIdAsync(Guid telegramUserId) =>
            await this.leadService.RetrieveAllLeads()
                .FirstOrDefaultAsync(lead => lead.TelegramUserId == telegramUserId
                    && (lead.Status == LeadStatus.New || lead.Status == LeadStatus.Contacted));

        public async ValueTask<bool> UpdateLeadAsync(
            Guid leadId,
            LeadStatus status,
            string note,
            Guid handledById)
        {
            Lead maybeLead = await this.leadService.RetrieveAllLeads()
                .FirstOrDefaultAsync(lead => lead.LeadId == leadId);

            if (maybeLead is null)
            {
                return false;
            }

            maybeLead.Status = status;
            maybeLead.Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            maybeLead.HandledById = handledById;
            maybeLead.UpdatedAt = DateTime.UtcNow;
            await this.leadService.ModifyLeadAsync(maybeLead);

            return true;
        }
    }
}
