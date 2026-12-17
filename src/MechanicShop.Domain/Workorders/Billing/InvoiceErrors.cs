using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Workorders.Billing
{
    public static class InvoiceErrors
    {
        public static readonly Error WorkOrderIdInvalid = Error.Validation(
            code: "Invoice.WorkOrderId.Invalid",
            description: "WorkOrderId is invalid");

        public static readonly Error LineItemsEmpty = Error.Validation(
            code: "Invoice.LineItems.Empty",
            description: "Invoice must have line items");

        public static readonly Error InvoiceLocked = Error.Validation(
            code: "Invoice.Locked",
            description: "Invoice is locked");

        public static readonly Error DiscountNegative = Error.Validation(
            code: "Invoice.Discount.Negative",
            description: "Discount cannot be negative");

        public static readonly Error DiscountExceedsSubtotal = Error.Validation(
            code: "Invoice.Discount.ExceedsSubtotal",
            description: "Discount exceeds subtotal");

        public static readonly Error DateTimeProviderNull = Error.Validation(
            code: "Invoice.DateTimeProvider.Null",
            description: "DateTimeProvider cannot be null");
        public static readonly Error TaxAmountInvalid = Error.Validation(
            code: "Invoice.TaxAmount.Invalid",
            description: "Tax amount cannot be negative");

        public static readonly Error DiscountTypeInvalid = Error.Validation(
            code: "Invoice.DiscountType.Invalid",
            description: "DiscountType type is invalid");

        public static readonly Error DiscountPercentageInvalid = Error.Validation(
            code: "Invoice.Discount.Percentage.Invalid",
            description: "Discount percentage is invalid");
        public static readonly Error CalculatedDiscountInvalid = Error.Validation(
            code: "Invoice.Discount.calculatedDiscount.Invalid",
            description: "Calculated discount is invalid");
    }
}
