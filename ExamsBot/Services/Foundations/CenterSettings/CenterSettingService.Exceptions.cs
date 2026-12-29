// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.CenterSettings;
using ExamsBot.Models.CenterSettings.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.CenterSettings
{
    public partial class CenterSettingService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<CenterSetting> ReturningCenterSettingFunction();
        private delegate IQueryable<CenterSetting> ReturningQueryableCenterSettingFunction();

        private async ValueTask<CenterSetting> TryCatch(ReturningCenterSettingFunction returningCenterSettingFunction)
        {
            try
            {
                return await returningCenterSettingFunction();
            }
            catch (NullCenterSettingException nullCenterSettingException)
            {
                throw CreateAndLogValidationException(nullCenterSettingException);
            }
            catch (InvalidCenterSettingException invalidCenterSettingException)
            {
                throw CreateAndLogValidationException(invalidCenterSettingException);
            }
            catch (NotFoundCenterSettingException notFoundCenterSettingException)
            {
                throw CreateAndLogValidationException(notFoundCenterSettingException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsCenterSettingException =
                    new AlreadyExistsCenterSettingException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsCenterSettingException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedCenterSettingStorageException =
                    new FailedCenterSettingStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedCenterSettingStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedCenterSettingStorageException =
                    new FailedCenterSettingStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedCenterSettingStorageException);
            }
            catch (Exception exception)
            {
                var failedCenterSettingServiceException =
                    new FailedCenterSettingServiceException(exception);

                throw CreateAndLogServiceException(failedCenterSettingServiceException);
            }
        }

        private IQueryable<CenterSetting> TryCatch(
            ReturningQueryableCenterSettingFunction returningQueryableCenterSettingFunction)
        {
            try
            {
                return returningQueryableCenterSettingFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedCenterSettingStorageException =
                    new FailedCenterSettingStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedCenterSettingStorageException);
            }
            catch (Exception exception)
            {
                var failedCenterSettingServiceException =
                    new FailedCenterSettingServiceException(exception);

                throw CreateAndLogServiceException(failedCenterSettingServiceException);
            }
        }

        private CenterSettingValidationException CreateAndLogValidationException(Exception exception)
        {
            var centerSettingValidationException = new CenterSettingValidationException(exception);
            this.loggingBroker.LogError(centerSettingValidationException);

            return centerSettingValidationException;
        }

        private CenterSettingDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var centerSettingDependencyException = new CenterSettingDependencyException(exception);
            this.loggingBroker.LogError(centerSettingDependencyException);

            return centerSettingDependencyException;
        }

        private CenterSettingDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var centerSettingDependencyException = new CenterSettingDependencyException(exception);
            this.loggingBroker.LogCritical(centerSettingDependencyException);

            return centerSettingDependencyException;
        }

        private CenterSettingServiceException CreateAndLogServiceException(Xeption exception)
        {
            var centerSettingServiceException = new CenterSettingServiceException(exception);
            this.loggingBroker.LogError(centerSettingServiceException);

            return centerSettingServiceException;
        }
    }
}
