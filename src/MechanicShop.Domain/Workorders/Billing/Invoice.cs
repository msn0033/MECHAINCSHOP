using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using Microsoft.IdentityModel.Tokens.Experimental;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Workorders.Billing
{
    public sealed class Invoice : AuditableEntity
    {
        public Guid WorkOrderId { get; }

        public decimal DiscountAmount { get; private set; }
        public decimal TaxAmount { get; }
        public decimal Subtotal => _lineItems.Sum(x => x.LineTotal);
        public decimal Total => Subtotal - DiscountAmount + TaxAmount;
        public DateTimeOffset IssuedAtUtc { get; private set; }
        public DateTimeOffset PaidAt { get; private set; }

        public InvoiceStatus Status { get; private set; }
        private readonly List<InvoiceLineItem> _lineItems = [];
        public IReadOnlyList<InvoiceLineItem> LineItems => _lineItems.AsReadOnly();



        public WorkOrder? WorkOrder { get; set; }

        private Invoice()
        {

        }
        private Invoice(
            Guid id,
            Guid workOrderId,
            DateTimeOffset issuedAtUtc,
            List<InvoiceLineItem> lineItems,
            decimal discountAmount,
            decimal taxAmount
            ) : base(id)
        {
            WorkOrderId = workOrderId;
            IssuedAtUtc = issuedAtUtc;
            DiscountAmount = discountAmount;
            Status = InvoiceStatus.Unpaid;
            TaxAmount = taxAmount;
            _lineItems = lineItems;
        }

        public static Result<Invoice> Create(
            Guid id,
            Guid worokOrderId,
            List<InvoiceLineItem> items,
            decimal discountAmount,
            decimal taxAmount,
            TimeProvider datetime)
        {
            if (worokOrderId == Guid.Empty)
                return InvoiceErrors.WorkOrderIdInvalid;
            if (items is null || items.Count == 0)
                return InvoiceErrors.LineItemsEmpty;

            return new Invoice(id, worokOrderId, datetime.GetUtcNow(), items, discountAmount, taxAmount);

        }

        public Result<Updated> ApplyDiscount(decimal discountAmount)
        {
            if (Status != InvoiceStatus.Unpaid)
                return InvoiceErrors.InvoiceLocked;

            if (discountAmount < 0)
                return InvoiceErrors.DiscountNegative;

            if (discountAmount > Subtotal)
                return InvoiceErrors.DiscountExceedsSubtotal;

            DiscountAmount = discountAmount;
            return Result.Updated;
        }

        public Result<Updated> MarkAsPaid(TimeProvider timeProvider)
        {
            if (Status != InvoiceStatus.Unpaid)
                return InvoiceErrors.InvoiceLocked;

            Status = InvoiceStatus.Paid;
            PaidAt = timeProvider.GetUtcNow();

            return Result.Updated;

        }

    }
}
