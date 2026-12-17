using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Domain.Workorders.Billing;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Mappers
{
    public static class InvoiceMapper
    {
        public static InvoiceDto ToDto(this Invoice entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(entity));
            return new InvoiceDto
            {
                InvoiceId = entity.Id,
                WorkOrderId = entity.WorkOrderId,
                IssuedAtUtc = entity.IssuedAtUtc,
                Customer= entity.WorkOrder!.Vehicle!.Customer!.ToDto(),
                Subtotal=entity.Subtotal,
                Total = entity.Total,
                TaxAmount = entity.TaxAmount,
                PaymentStatus = entity.Status.ToString(),
                Items= entity.LineItems.ToDtos(),
                //Discount
                DiscountAmount = entity.DiscountAmount,
                DiscountTypeApplied = entity.DiscountTypeApplied,
                DiscountValue = entity.DiscountValue,



            };
        }

        public static List<InvoiceDto> ToDto(this IEnumerable<Invoice> entities)
        {
            ArgumentNullException.ThrowIfNull(entities, nameof(entities));
            return [.. entities.Select(x=>x.ToDto())];
        }

        public static InvoiceLineItemDto ToDto(this InvoiceLineItem entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            return new InvoiceLineItemDto
            {
                Description = entity.Description,
                Quantity = entity.Quantity,
                UnitPrice = entity.UnitPrice,
                InvoiceId = entity.InvoiceId,
                LineNumber = entity.LineNumber,
                LineTotal = entity.LineTotal
            };
        }

        public static List<InvoiceLineItemDto> ToDtos(this IEnumerable <InvoiceLineItem>entities)
        {
            ArgumentNullException.ThrowIfNull(entities, nameof(entities));
            return [.. entities.Select(x => x.ToDto())];
        }
    }
}
