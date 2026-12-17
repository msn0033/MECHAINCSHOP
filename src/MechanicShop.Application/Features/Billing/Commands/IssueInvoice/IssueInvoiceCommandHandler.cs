using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Application.Features.Billing.Mappers;
using MechanicShop.Domain.Common.Constants;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders.Billing;
using MechanicShop.Domain.Workorders.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Commands.IssueInvoice
{
    public sealed class IssueInvoiceCommandHandler(
        ILogger<IssueInvoiceCommandHandler> _logger,
        IAppDbContext _context,
        HybridCache _cache,
        TimeProvider _datetime)
        : IRequestHandler<IssueInvoiceCommand, Result<InvoiceDto>>
    {
        public async Task<Result<InvoiceDto>> Handle(IssueInvoiceCommand command, CancellationToken ct)
        {
            var workOrder = _context.WorkOrders
                .Include(x => x.Vehicle)
                   .ThenInclude(x => x!.Customer)
                .Include(x => x.RepairTasks)
                   .ThenInclude(r => r.Parts)
                .FirstOrDefault(x => x.Id == command.workOrderId);

            if (workOrder is null)
            {
                _logger.LogWarning("Invice issuance failed. workOrder {WorkOrderId} not found", command.workOrderId);
                return ApplicationErrors.WorkOrderNotFound;
            }
            if (workOrder.State != WorkOrderState.Completed)
            {
                _logger.LogWarning("Invice issuance failed. workOrder {WorkOrderId} is not in a completed state", command.workOrderId);
                return ApplicationErrors.WorkOrderMustBeCompletedForInvoicing;
            }

            Guid invoiceId = Guid.NewGuid();
            var lineItems = new List<InvoiceLineItem>();
            int lineNumber = 1;

            foreach (var (task, taskIndex) in workOrder.RepairTasks.Select((t, i) => (t, i + 1)))
            {
                var partsSummary = task.Parts.Any()
                    ? string.Join(Environment.NewLine, task.Parts.Select(p => $"   * {p.Name}  x{p.Quantity} @ {p.Cost}")) : "*No parts used";
                var lineItemDescription =
                    $"{taskIndex}: {task.Name}{Environment.NewLine}" +
                    $"Labor = {task.LaborCost:C}{Environment.NewLine}" +
                    $"Parts = {Environment.NewLine}{partsSummary}";
                var totalPartsCost = task.Parts.Sum(p => p.Cost * p.Quantity);
                var totalTaskCost = task.LaborCost + totalPartsCost;

                var lineItemResult = InvoiceLineItem.Create(
                                        invoiceId: invoiceId,
                                        lineNumber: lineNumber++,
                                        description: lineItemDescription,
                                        quantity: 1,
                                        unitPrice: totalTaskCost);

                if (lineItemResult.IsError)
                    return lineItemResult.Errors;
                lineItems.Add(lineItemResult.Value);

            }

            var subtotal = lineItems.Sum(x => x.LineTotal);
            var taxAmount = subtotal * MechanicShopConstants.TaxRate;
            var discountAmount = workOrder.DiscountAmount ?? 0m;
            var discountValue = workOrder.DiscountValue ?? 0m;
            var discountType = workOrder.DiscountTypeApplied ?? DiscountType.None;

            var createInvoiceResult = Invoice.Create(
                id: invoiceId,
                worokOrderId: workOrder.Id,
                items: lineItems,
                taxAmount: taxAmount,
                datetime: _datetime,
                discountType: discountType,
                discountValue: discountValue,
                discountAmount: discountAmount);

            if (createInvoiceResult.IsError)
            {
                _logger.LogWarning(
                    "Invice issuance failed. workOrder {WorkOrderId}. invoice creation failed .Errors: {@Errors}",
                    command.workOrderId,
                    createInvoiceResult.Errors);

                return createInvoiceResult.Errors;
            }

            var invoice = createInvoiceResult.Value;
            await _context.Invoices.AddAsync(invoice, ct);
            await _context.SaveChangesAsync(ct);
            await _cache.RemoveByTagAsync("invoices", ct);

            _logger.LogInformation("Invoice {InvoiceId} issued for workOrder {WorkOrderId}", invoice.Id, workOrder.Id);
          
            return invoice.ToDto();
        }
    }
}
