// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using ExamsBot.Models.Payments;
using ExamsBot.Models.Payments.Exceptions;

namespace ExamsBot.Services.Foundations.Payments
{
    public partial class PaymentService
    {
        private void ValidatePaymentOnAdd(Payment payment)
        {
            ValidatePaymentIsNotNull(payment);
            ValidatePaymentId(payment.PaymentId);
            ValidatePaymentFields(payment);

            if (IsDateNotRecent(payment.CreatedAt))
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.CreatedAt),
                    parameterValue: payment.CreatedAt);
            }
        }

        private void ValidatePaymentOnModify(Payment payment)
        {
            ValidatePaymentIsNotNull(payment);
            ValidatePaymentId(payment.PaymentId);
            ValidatePaymentFields(payment);

            if (!payment.UpdatedAt.HasValue || IsDateNotRecent(payment.UpdatedAt.Value))
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.UpdatedAt),
                    parameterValue: payment.UpdatedAt);
            }
        }

        private static void ValidatePaymentFields(Payment payment)
        {
            if (payment.StudentId == default)
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.StudentId),
                    parameterValue: payment.StudentId);
            }

            if (payment.GroupId == default)
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.GroupId),
                    parameterValue: payment.GroupId);
            }

            if (payment.RecordedById == default)
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.RecordedById),
                    parameterValue: payment.RecordedById);
            }

            if (payment.Amount <= 0)
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.Amount),
                    parameterValue: payment.Amount);
            }

            // The period is a whole month: its first day at 00:00
            if (payment.PeriodMonth == default ||
                payment.PeriodMonth.Day != 1 ||
                payment.PeriodMonth != payment.PeriodMonth.Date)
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.PeriodMonth),
                    parameterValue: payment.PeriodMonth);
            }

            if (payment.CreatedAt == default)
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.CreatedAt),
                    parameterValue: payment.CreatedAt);
            }
        }

        private static void ValidatePaymentId(Guid paymentId)
        {
            if (paymentId == default)
            {
                throw new InvalidPaymentException(
                    parameterName: nameof(Payment.PaymentId),
                    parameterValue: paymentId);
            }
        }

        private static void ValidatePaymentIsNotNull(Payment payment)
        {
            if (payment is null)
            {
                throw new NullPaymentException();
            }
        }

        private static void ValidateStoragePayment(Payment storagePayment, Guid paymentId)
        {
            if (storagePayment is null)
            {
                throw new NotFoundPaymentException(paymentId);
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
