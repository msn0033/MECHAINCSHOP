
using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer
{
    public sealed record UpdateCustomerCommand
   (
        Guid CustomerId,
        string Name,
        string PhoneNumber,
        string Email,
        List<UpdateVehicleCommand> Vehicles
    ):IRequest<Result<Updated>>;
}
