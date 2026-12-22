// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.Leads;

namespace ExamsBot.Services.Foundations.Leads
{
    public partial class LeadService : ILeadService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public LeadService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Lead> AddLeadAsync(Lead lead) =>
            TryCatch(async () =>
            {
                ValidateLeadOnAdd(lead);

                return await this.storageBroker.InsertLeadAsync(lead);
            });

        public IQueryable<Lead> RetrieveAllLeads() =>
            TryCatch(() => this.storageBroker.SelectAllLeads());

        public ValueTask<Lead> RetrieveLeadByIdAsync(Guid leadId) =>
            TryCatch(async () =>
            {
                ValidateLeadId(leadId);

                Lead maybeLead =
                    await this.storageBroker.SelectLeadByIdAsync(leadId);

                ValidateStorageLead(maybeLead, leadId);

                return maybeLead;
            });

        public ValueTask<Lead> ModifyLeadAsync(Lead lead) =>
            TryCatch(async () =>
            {
                ValidateLeadOnModify(lead);

                Lead maybeLead =
                    await this.storageBroker.SelectLeadByIdAsync(lead.LeadId);

                ValidateStorageLead(maybeLead, lead.LeadId);

                return await this.storageBroker.UpdateLeadAsync(lead);
            });

        public ValueTask<Lead> RemoveLeadAsync(Lead lead) =>
            TryCatch(async () =>
            {
                ValidateLeadIsNotNull(lead);
                ValidateLeadId(lead.LeadId);

                Lead maybeLead =
                    await this.storageBroker.SelectLeadByIdAsync(lead.LeadId);

                ValidateStorageLead(maybeLead, lead.LeadId);

                return await this.storageBroker.DeleteLeadAsync(maybeLead);
            });
    }
}
