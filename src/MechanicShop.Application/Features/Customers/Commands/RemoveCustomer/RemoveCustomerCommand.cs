using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Commands.RemoveCustomer
{
    public sealed record RemoveCustomerCommand(Guid CustomerId) 
        : IRequest<Result<Deleted>>;

}
