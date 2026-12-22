// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Leads;
using ExamsBot.Models.Leads.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.Leads
{
    public partial class LeadService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<Lead> ReturningLeadFunction();
        private delegate IQueryable<Lead> ReturningQueryableLeadFunction();

        private async ValueTask<Lead> TryCatch(ReturningLeadFunction returningLeadFunction)
        {
            try
            {
                return await returningLeadFunction();
            }
            catch (NullLeadException nullLeadException)
            {
                throw CreateAndLogValidationException(nullLeadException);
            }
            catch (InvalidLeadException invalidLeadException)
            {
                throw CreateAndLogValidationException(invalidLeadException);
            }
            catch (NotFoundLeadException notFoundLeadException)
            {
                throw CreateAndLogValidationException(notFoundLeadException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsLeadException =
                    new AlreadyExistsLeadException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsLeadException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedLeadStorageException =
                    new FailedLeadStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedLeadStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedLeadStorageException =
                    new FailedLeadStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedLeadStorageException);
            }
            catch (Exception exception)
            {
                var failedLeadServiceException =
                    new FailedLeadServiceException(exception);

                throw CreateAndLogServiceException(failedLeadServiceException);
            }
        }

        private IQueryable<Lead> TryCatch(
            ReturningQueryableLeadFunction returningQueryableLeadFunction)
        {
            try
            {
                return returningQueryableLeadFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedLeadStorageException =
                    new FailedLeadStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedLeadStorageException);
            }
            catch (Exception exception)
            {
                var failedLeadServiceException =
                    new FailedLeadServiceException(exception);

                throw CreateAndLogServiceException(failedLeadServiceException);
            }
        }

        private LeadValidationException CreateAndLogValidationException(Exception exception)
        {
            var leadValidationException = new LeadValidationException(exception);
            this.loggingBroker.LogError(leadValidationException);

            return leadValidationException;
        }

        private LeadDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var leadDependencyException = new LeadDependencyException(exception);
            this.loggingBroker.LogError(leadDependencyException);

            return leadDependencyException;
        }

        private LeadDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var leadDependencyException = new LeadDependencyException(exception);
            this.loggingBroker.LogCritical(leadDependencyException);

            return leadDependencyException;
        }

        private LeadServiceException CreateAndLogServiceException(Xeption exception)
        {
            var leadServiceException = new LeadServiceException(exception);
            this.loggingBroker.LogError(leadServiceException);

            return leadServiceException;
        }
    }
}
