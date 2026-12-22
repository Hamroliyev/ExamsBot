// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Appeals;
using ExamsBot.Models.Appeals.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.Appeals
{
    public partial class AppealService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<Appeal> ReturningAppealFunction();
        private delegate IQueryable<Appeal> ReturningQueryableAppealFunction();

        private async ValueTask<Appeal> TryCatch(ReturningAppealFunction returningAppealFunction)
        {
            try
            {
                return await returningAppealFunction();
            }
            catch (NullAppealException nullAppealException)
            {
                throw CreateAndLogValidationException(nullAppealException);
            }
            catch (InvalidAppealException invalidAppealException)
            {
                throw CreateAndLogValidationException(invalidAppealException);
            }
            catch (NotFoundAppealException notFoundAppealException)
            {
                throw CreateAndLogValidationException(notFoundAppealException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsAppealException =
                    new AlreadyExistsAppealException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsAppealException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedAppealStorageException =
                    new FailedAppealStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedAppealStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedAppealStorageException =
                    new FailedAppealStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedAppealStorageException);
            }
            catch (Exception exception)
            {
                var failedAppealServiceException =
                    new FailedAppealServiceException(exception);

                throw CreateAndLogServiceException(failedAppealServiceException);
            }
        }

        private IQueryable<Appeal> TryCatch(
            ReturningQueryableAppealFunction returningQueryableAppealFunction)
        {
            try
            {
                return returningQueryableAppealFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedAppealStorageException =
                    new FailedAppealStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedAppealStorageException);
            }
            catch (Exception exception)
            {
                var failedAppealServiceException =
                    new FailedAppealServiceException(exception);

                throw CreateAndLogServiceException(failedAppealServiceException);
            }
        }

        private AppealValidationException CreateAndLogValidationException(Exception exception)
        {
            var appealValidationException = new AppealValidationException(exception);
            this.loggingBroker.LogError(appealValidationException);

            return appealValidationException;
        }

        private AppealDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var appealDependencyException = new AppealDependencyException(exception);
            this.loggingBroker.LogError(appealDependencyException);

            return appealDependencyException;
        }

        private AppealDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var appealDependencyException = new AppealDependencyException(exception);
            this.loggingBroker.LogCritical(appealDependencyException);

            return appealDependencyException;
        }

        private AppealServiceException CreateAndLogServiceException(Xeption exception)
        {
            var appealServiceException = new AppealServiceException(exception);
            this.loggingBroker.LogError(appealServiceException);

            return appealServiceException;
        }
    }
}
