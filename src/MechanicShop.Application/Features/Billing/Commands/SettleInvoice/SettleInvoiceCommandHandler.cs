using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Commands.SettleInvoice
{
    public class SettleInvoiceCommandHandler(
        ILogger<SettleInvoiceCommandHandler> _logger,
        IAppDbContext _context,
        HybridCache _cache,
        TimeProvider _datetime)
        : IRequestHandler<SettleInvoiceCommand, Result<Success>>
    {
        public async Task<Result<Success>> Handle(SettleInvoiceCommand command, CancellationToken ct)
        {
            //var invoice_ = await _context.Invoices.FindAsync(new object[] { command.InvoiceId }, ct);
            //or
            var invoice=await _context.Invoices.FirstOrDefaultAsync(x=>x.Id == command.InvoiceId, ct);
            if(invoice is null)
            {
                _logger.LogWarning("Invoice settlement failed. Invoice {InvoiceId} not found", command.InvoiceId);
                return ApplicationErrors.InvoiceNotFound;
            }

            var payInvoiceResult = invoice.MarkAsPaid(_datetime);

            if(payInvoiceResult.IsError)
            {
                _logger.LogWarning("Invoice settlement failed. Invoice {InvoiceId} could not be marked as paid. Reason: {Reason}",
                    invoice.Id,
                    payInvoiceResult.Errors);
                return payInvoiceResult.Errors;
            }

            await _context.SaveChangesAsync(ct);
            await _cache.RemoveByTagAsync("invoice", ct);
            _logger.LogInformation("Invoice {InvoiceId} settled successfully paid", invoice.Id);

            return Result.Success;

        }
    }
}
