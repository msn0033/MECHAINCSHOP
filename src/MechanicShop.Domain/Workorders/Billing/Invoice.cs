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


        //Discount
        public DiscountType? DiscountTypeApplied { get; private set; }
        public decimal DiscountValue { get; private set; }
        public decimal DiscountAmount { get; private set; }

        public decimal TaxAmount { get; }
        public decimal Subtotal => _lineItems.Sum(x => x.LineTotal);
        public decimal Total => Subtotal - DiscountAmount + TaxAmount;

        // Dates
        public DateTimeOffset IssuedAtUtc { get; }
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
            DiscountType? discountType,
            decimal discountValue,
            decimal discountAmount,
            decimal taxAmount
            ) : base(id)
        {
            WorkOrderId = workOrderId;
            IssuedAtUtc = issuedAtUtc;
            DiscountTypeApplied = discountType;
            DiscountValue = discountValue;
            DiscountAmount = discountAmount;
            Status = InvoiceStatus.Unpaid;
            TaxAmount = taxAmount;
            _lineItems = lineItems;
        }

        public static Result<Invoice> Create(
            Guid id,
            Guid worokOrderId,
            List<InvoiceLineItem> items,
            DiscountType? discountType,
            decimal discountValue,
            decimal discountAmount,
            decimal taxAmount,
            TimeProvider datetime)
        {
            if (worokOrderId == Guid.Empty)
                return InvoiceErrors.WorkOrderIdInvalid;

            if (items is null || items.Count == 0)
                return InvoiceErrors.LineItemsEmpty;

            if (datetime is null)
                return InvoiceErrors.DateTimeProviderNull;

            if (taxAmount < 0)
                return InvoiceErrors.TaxAmountInvalid;

            if (discountAmount < 0 || discountValue < 0)
                return InvoiceErrors.DiscountNegative;

            if (discountType is null or DiscountType.None)
            {
                if (discountAmount != 0 || discountValue != 0)
                    return InvoiceErrors.DiscountNegative;

            }

            else
            {
                if (!Enum.IsDefined(typeof(DiscountType), discountType.Value))
                    return InvoiceErrors.DiscountTypeInvalid;

                if (discountType == DiscountType.Percentage && discountValue > 100)
                    return InvoiceErrors.DiscountPercentageInvalid;

                if (discountAmount > items.Sum(x => x.LineTotal))
                    return InvoiceErrors.DiscountExceedsSubtotal;
            }

            return new Invoice(id, worokOrderId, datetime.GetUtcNow(), items, discountType, discountValue, discountAmount, taxAmount);

        }

        public Result<Updated> ApplyDiscount(DiscountType? discountType, decimal discountValue)
        {
            if (Status != InvoiceStatus.Unpaid)
                return InvoiceErrors.InvoiceLocked;

            if (discountType is null)
                return InvoiceErrors.DiscountTypeInvalid;

            if (discountValue < 0)
                return InvoiceErrors.DiscountNegative;

            if (discountValue > Subtotal)
                return InvoiceErrors.DiscountExceedsSubtotal;



            var calculatedDiscount = discountType switch
            {
                DiscountType.FixedAmount => discountValue,

                DiscountType.Percentage when discountValue <= 100
                                => Subtotal * (discountValue / 100),
                _ => -1m
            };

            if (calculatedDiscount < 0)
                return InvoiceErrors.CalculatedDiscountInvalid;

            calculatedDiscount = decimal.Round(calculatedDiscount, 2,
                                         MidpointRounding.AwayFromZero);

            if (calculatedDiscount > Subtotal)
                return InvoiceErrors.DiscountExceedsSubtotal;
            DiscountAmount = calculatedDiscount;
            DiscountValue = discountValue;
            DiscountTypeApplied = discountType;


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
