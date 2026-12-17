using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Commands.IssueInvoice
{
    public sealed class IssueInvoiceCommandValidator :AbstractValidator<IssueInvoiceCommand>
    {
        public IssueInvoiceCommandValidator()
        {
            RuleFor(x=>x.workOrderId)
                .NotEmpty()
                .WithErrorCode("Work_OrderId_is_required")
                .WithMessage("Work OrderId is required.");

        }
    }
}
