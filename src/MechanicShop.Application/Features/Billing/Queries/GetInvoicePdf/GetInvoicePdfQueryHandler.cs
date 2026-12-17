using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Queries.GetInvoicePdf
{
    public class GetInvoicePdfQueryHandler(
        ILogger<GetInvoicePdfQueryHandler> _logger,
        IAppDbContext _context,
        IInvoicePdfGenerator _invoicePdfGenerator
    ) : IRequestHandler<GetInvoicePdfQuery, Result<InvoicePdfDto>>
    {
        public async Task<Result<InvoicePdfDto>> Handle(GetInvoicePdfQuery query, CancellationToken ct)
        {
            var invoice = await _context.Invoices
                .AsNoTracking()
                .Include(x => x.LineItems)
                .FirstOrDefaultAsync(x => x.Id == query.InvoiceId, ct);
            if(invoice is null)
            {
                _logger.LogWarning("Invoice with id {InvoiceId} not found", query.InvoiceId);
               // return ApplicationErrors.InvoiceNotFound;
               //or
               return Error.NotFound("Invoice not found");
            }

            try
            {
                var pdfBytes = _invoicePdfGenerator.Generate(invoice);
                var invoicepdf = new InvoicePdfDto
                {
                    Content = pdfBytes,
                    FileName = $"invoice-{invoice.Id}.pdf"
                };
                return invoicepdf;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to  generate PDF for invoiceId: {InvoiceId}", query.InvoiceId);
                return Error.Failure("An error occurred while generating the invoice PDF.");
               
            }
        }
    }
}
