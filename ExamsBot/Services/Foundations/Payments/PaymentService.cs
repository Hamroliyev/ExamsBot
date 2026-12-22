// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Brokers.DateTimes;
using ExamsBot.Brokers.Loggings;
using ExamsBot.Brokers.Storages;
using ExamsBot.Models.Payments;

namespace ExamsBot.Services.Foundations.Payments
{
    public partial class PaymentService : IPaymentService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public PaymentService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Payment> AddPaymentAsync(Payment payment) =>
            TryCatch(async () =>
            {
                ValidatePaymentOnAdd(payment);

                return await this.storageBroker.InsertPaymentAsync(payment);
            });

        public IQueryable<Payment> RetrieveAllPayments() =>
            TryCatch(() => this.storageBroker.SelectAllPayments());

        public ValueTask<Payment> RetrievePaymentByIdAsync(Guid paymentId) =>
            TryCatch(async () =>
            {
                ValidatePaymentId(paymentId);

                Payment maybePayment =
                    await this.storageBroker.SelectPaymentByIdAsync(paymentId);

                ValidateStoragePayment(maybePayment, paymentId);

                return maybePayment;
            });

        public ValueTask<Payment> ModifyPaymentAsync(Payment payment) =>
            TryCatch(async () =>
            {
                ValidatePaymentOnModify(payment);

                Payment maybePayment =
                    await this.storageBroker.SelectPaymentByIdAsync(payment.PaymentId);

                ValidateStoragePayment(maybePayment, payment.PaymentId);

                return await this.storageBroker.UpdatePaymentAsync(payment);
            });

        public ValueTask<Payment> RemovePaymentAsync(Payment payment) =>
            TryCatch(async () =>
            {
                ValidatePaymentIsNotNull(payment);
                ValidatePaymentId(payment.PaymentId);

                Payment maybePayment =
                    await this.storageBroker.SelectPaymentByIdAsync(payment.PaymentId);

                ValidateStoragePayment(maybePayment, payment.PaymentId);

                return await this.storageBroker.DeletePaymentAsync(maybePayment);
            });
    }
}
