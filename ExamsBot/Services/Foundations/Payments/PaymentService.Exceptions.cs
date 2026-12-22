// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Payments;
using ExamsBot.Models.Payments.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace ExamsBot.Services.Foundations.Payments
{
    public partial class PaymentService
    {
        private const int SqliteConstraintErrorCode = 19;

        private delegate ValueTask<Payment> ReturningPaymentFunction();
        private delegate IQueryable<Payment> ReturningQueryablePaymentFunction();

        private async ValueTask<Payment> TryCatch(ReturningPaymentFunction returningPaymentFunction)
        {
            try
            {
                return await returningPaymentFunction();
            }
            catch (NullPaymentException nullPaymentException)
            {
                throw CreateAndLogValidationException(nullPaymentException);
            }
            catch (InvalidPaymentException invalidPaymentException)
            {
                throw CreateAndLogValidationException(invalidPaymentException);
            }
            catch (NotFoundPaymentException notFoundPaymentException)
            {
                throw CreateAndLogValidationException(notFoundPaymentException);
            }
            catch (DbUpdateException dbUpdateException)
                when (dbUpdateException.InnerException is SqliteException
                    { SqliteErrorCode: SqliteConstraintErrorCode })
            {
                var alreadyExistsPaymentException =
                    new AlreadyExistsPaymentException(dbUpdateException);

                throw CreateAndLogValidationException(alreadyExistsPaymentException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedPaymentStorageException =
                    new FailedPaymentStorageException(dbUpdateException);

                throw CreateAndLogDependencyException(failedPaymentStorageException);
            }
            catch (SqliteException sqliteException)
            {
                var failedPaymentStorageException =
                    new FailedPaymentStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedPaymentStorageException);
            }
            catch (Exception exception)
            {
                var failedPaymentServiceException =
                    new FailedPaymentServiceException(exception);

                throw CreateAndLogServiceException(failedPaymentServiceException);
            }
        }

        private IQueryable<Payment> TryCatch(
            ReturningQueryablePaymentFunction returningQueryablePaymentFunction)
        {
            try
            {
                return returningQueryablePaymentFunction();
            }
            catch (SqliteException sqliteException)
            {
                var failedPaymentStorageException =
                    new FailedPaymentStorageException(sqliteException);

                throw CreateAndLogCriticalDependencyException(failedPaymentStorageException);
            }
            catch (Exception exception)
            {
                var failedPaymentServiceException =
                    new FailedPaymentServiceException(exception);

                throw CreateAndLogServiceException(failedPaymentServiceException);
            }
        }

        private PaymentValidationException CreateAndLogValidationException(Exception exception)
        {
            var paymentValidationException = new PaymentValidationException(exception);
            this.loggingBroker.LogError(paymentValidationException);

            return paymentValidationException;
        }

        private PaymentDependencyException CreateAndLogDependencyException(Xeption exception)
        {
            var paymentDependencyException = new PaymentDependencyException(exception);
            this.loggingBroker.LogError(paymentDependencyException);

            return paymentDependencyException;
        }

        private PaymentDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var paymentDependencyException = new PaymentDependencyException(exception);
            this.loggingBroker.LogCritical(paymentDependencyException);

            return paymentDependencyException;
        }

        private PaymentServiceException CreateAndLogServiceException(Xeption exception)
        {
            var paymentServiceException = new PaymentServiceException(exception);
            this.loggingBroker.LogError(paymentServiceException);

            return paymentServiceException;
        }
    }
}
