using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Customers.Vehicles
{
    public static class VehicleErrors
    {
        public static Error MakeRequired =>
            Error.Validation("Vehicle_Make_Required", "Vehicle make is required");
        public static Error ModelRequired =>
            Error.Validation("Vehicle_Model_Required", "Vehicle model is required");
        public static Error YearInvalid =>
            Error.Validation("Vehicle_Invalid_Year", "Vehicle year is invalid");
        public static Error LicensePlateRequired =>
            Error.Validation("Vehicle_LicensePlate_Make_Required", "Vehicle license plate is invalid");
    }
}
