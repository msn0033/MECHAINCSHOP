using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer
{
    public sealed record UpdateVehicleCommand
    (
         Guid? VehicleId,
        string Make,
        string Model,
        int Year,
        string LicensePlate
    ) : IRequest;
}
