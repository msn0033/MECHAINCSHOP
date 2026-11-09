using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Dtos
{
    public record VehicleDto(
        Guid VehicleId,
        string Make,
        string Model,
        int Year,
        string LicensePlate
    );

}
