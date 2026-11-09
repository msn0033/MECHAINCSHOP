using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Employees
{
    public static class EmployeeErrors
    {
        public static readonly Error IdRequired=
            Error.Validation(
                code: "Employee_Id_Required",
                description: "Employee Id is required."
            );
        public static readonly Error FirstNameRequired =
            Error.Validation(
                code: "Employee_FirstName_Required",
                description: "Employee First Name is required."
            );
        public static readonly Error LastNameRequired =
            Error.Validation(
                code: "Employee_LastName_Required",
                description: "Employee Last Name is required."
            );
        public static readonly Error RoleInvalid =
            Error.Validation(
                code: "Employee_Role_Invalid",
                description: "Invalid role assigned to employee."
            );

    }
}
