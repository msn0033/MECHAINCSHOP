using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Commands.RemoveCustomer
{
    public class RemoveCustomerCommandValidator:AbstractValidator<RemoveCustomerCommand>
    {
        public RemoveCustomerCommandValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("CustomerId is required.")
                .Must(id => id != Guid.Empty).WithMessage("CustomerId cannot be an empty GUID.")
                .NotNull().WithMessage("CustomerId cannot be null.");

        }
    }
}
