// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamsBot.Models.Payments;

namespace ExamsBot.Services.Processings.Payments
{
    public interface IPaymentProcessingService
    {
        ValueTask<Payment> AddPaymentAsync(
            Guid studentId,
            Guid groupId,
            decimal amount,
            DateTime periodMonth,
            Guid recordedById);

        IQueryable<Payment> RetrieveAllPayments();
        ValueTask<List<Payment>> RetrievePaymentsByPeriodAsync(DateTime periodMonth);
        ValueTask<List<Payment>> RetrievePaymentsByStudentIdAsync(Guid studentId);

        // Returns false when there is no such payment
        ValueTask<bool> RemovePaymentAsync(Guid paymentId);
    }
}
