using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Domain.Workorders.Billing;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Dtos
{
    public class InvoiceDto
    {
        public Guid InvoiceId { get; set; }
        public Guid WorkOrderId { get; set; }
        public DateTimeOffset IssuedAtUtc { get; set; }
        public CustomerDto? Customer { get; set; }
        public VehicleDto? Vehicle { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Total { get; set; }
        public string? PaymentStatus { get; set; }
        public List<InvoiceLineItemDto> Items { get; set; } = [];

        //Discount
        public DiscountType? DiscountTypeApplied { get;  set; }
        public decimal DiscountValue { get;  set; }
        public decimal DiscountAmount { get;  set; }

    }
}
