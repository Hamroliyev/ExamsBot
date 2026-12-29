// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Payments;
using ExamsBot.Services.Foundations.Payments;
using Microsoft.EntityFrameworkCore;

namespace ExamsBot.Services.Processings.Payments
{
    public class PaymentProcessingService : IPaymentProcessingService
    {
        private readonly IPaymentService paymentService;

        public PaymentProcessingService(IPaymentService paymentService)
        {
            this.paymentService = paymentService;
        }

        public async ValueTask<Payment> AddPaymentAsync(
            Guid studentId,
            Guid groupId,
            decimal amount,
            DateTime periodMonth,
            Guid recordedById)
        {
            var payment = new Payment
            {
                PaymentId = Guid.NewGuid(),
                StudentId = studentId,
                GroupId = groupId,
                Amount = amount,
                PeriodMonth = MonthStart(periodMonth),
                RecordedById = recordedById,
                CreatedAt = DateTime.UtcNow
            };

            return await this.paymentService.AddPaymentAsync(payment);
        }

        public IQueryable<Payment> RetrieveAllPayments() =>
            this.paymentService.RetrieveAllPayments();

        public async ValueTask<List<Payment>> RetrievePaymentsByPeriodAsync(DateTime periodMonth)
        {
            DateTime period = MonthStart(periodMonth);

            return await this.paymentService.RetrieveAllPayments()
                .Where(payment => payment.PeriodMonth == period)
                .ToListAsync();
        }

        public async ValueTask<List<Payment>> RetrievePaymentsByStudentIdAsync(Guid studentId) =>
            await this.paymentService.RetrieveAllPayments()
                .Where(payment => payment.StudentId == studentId)
                .OrderByDescending(payment => payment.CreatedAt)
                .ToListAsync();

        public async ValueTask<bool> RemovePaymentAsync(Guid paymentId)
        {
            Payment maybePayment = await this.paymentService.RetrieveAllPayments()
                .FirstOrDefaultAsync(payment => payment.PaymentId == paymentId);

            if (maybePayment is null)
            {
                return false;
            }

            await this.paymentService.RemovePaymentAsync(maybePayment);

            return true;
        }

        private static DateTime MonthStart(DateTime date) =>
            new DateTime(date.Year, date.Month, 1);
    }
}
