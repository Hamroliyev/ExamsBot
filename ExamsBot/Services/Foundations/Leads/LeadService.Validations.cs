// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.Leads;
using ExamsBot.Models.Leads.Exceptions;

namespace ExamsBot.Services.Foundations.Leads
{
    public partial class LeadService
    {
        private void ValidateLeadOnAdd(Lead lead)
        {
            ValidateLeadIsNotNull(lead);
            ValidateLeadId(lead.LeadId);
            ValidateLeadFields(lead);

            if (IsDateNotRecent(lead.CreatedAt))
            {
                throw new InvalidLeadException(
                    parameterName: nameof(Lead.CreatedAt),
                    parameterValue: lead.CreatedAt);
            }
        }

        private void ValidateLeadOnModify(Lead lead)
        {
            ValidateLeadIsNotNull(lead);
            ValidateLeadId(lead.LeadId);
            ValidateLeadFields(lead);

            if (!lead.UpdatedAt.HasValue || IsDateNotRecent(lead.UpdatedAt.Value))
            {
                throw new InvalidLeadException(
                    parameterName: nameof(Lead.UpdatedAt),
                    parameterValue: lead.UpdatedAt);
            }
        }

        private static void ValidateLeadFields(Lead lead)
        {
            if (String.IsNullOrWhiteSpace(lead.FullName))
            {
                throw new InvalidLeadException(
                    parameterName: nameof(Lead.FullName),
                    parameterValue: lead.FullName);
            }

            // Without a phone number there is no way to contact the person
            if (String.IsNullOrWhiteSpace(lead.PhoneNumber))
            {
                throw new InvalidLeadException(
                    parameterName: nameof(Lead.PhoneNumber),
                    parameterValue: lead.PhoneNumber);
            }

            if (!Enum.IsDefined(lead.Status))
            {
                throw new InvalidLeadException(
                    parameterName: nameof(Lead.Status),
                    parameterValue: lead.Status);
            }

            if (lead.CreatedAt == default)
            {
                throw new InvalidLeadException(
                    parameterName: nameof(Lead.CreatedAt),
                    parameterValue: lead.CreatedAt);
            }
        }

        private static void ValidateLeadId(Guid leadId)
        {
            if (leadId == default)
            {
                throw new InvalidLeadException(
                    parameterName: nameof(Lead.LeadId),
                    parameterValue: leadId);
            }
        }

        private static void ValidateLeadIsNotNull(Lead lead)
        {
            if (lead is null)
            {
                throw new NullLeadException();
            }
        }

        private static void ValidateStorageLead(Lead storageLead, Guid leadId)
        {
            if (storageLead is null)
            {
                throw new NotFoundLeadException(leadId);
            }
        }

        private bool IsDateNotRecent(DateTime date)
        {
            DateTimeOffset currentDateTime =
                this.dateTimeBroker.GetCurrentDateTime();

            TimeSpan timeDifference = currentDateTime.Subtract(date);
            TimeSpan oneMinute = TimeSpan.FromMinutes(1);

            return timeDifference.Duration() > oneMinute;
        }
    }
}
