using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Application.Features.Billing.Mappers;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Queries.GetInvoiceById
{
    public class GetInvoiceByIdQueryHandler(
         ILogger<GetInvoiceByIdQueryHandler> _logger,
         IAppDbContext _context

        ) : IRequestHandler<GetInvoiceByIdQuery, Result<InvoiceDto>>
    {
        public async Task<Result<InvoiceDto>> Handle(GetInvoiceByIdQuery command, CancellationToken ct)
        {
            var invoice = await _context.Invoices
                .AsNoTracking()
                .Include(x => x.LineItems)
                .Include(x => x.WorkOrder)
                   .ThenInclude(v => v!.Vehicle)
                      .ThenInclude(c => c!.Customer)
                .FirstOrDefaultAsync(x => x.Id == command.invoiceId, ct);
            if(invoice is null)
            {
                _logger.LogWarning("Invoice with id {InvoiceId} not found.", command.invoiceId);
                return ApplicationErrors.InvoiceNotFound;
            }

            return invoice.ToDto();
        }
    }
}
