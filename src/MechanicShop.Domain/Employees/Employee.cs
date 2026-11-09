using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Employees
{
    public sealed class Employee:AuditableEntity
    {
        public string ? FirstName { get; }
        public string ? LastName { get; }
        public Role Role { get;}
        public string FullName => $"{FirstName} {LastName}";

        private Employee() { }
        private Employee(Guid id, string firstName, string lastName, Role role):base(id)
        {
           
            FirstName = firstName;
            LastName = lastName;
            Role = role;
        }

        public static Result<Employee> Create(Guid id,string firstName, string lastName, Role role)
        {
            if (id == Guid.Empty)
                return EmployeeErrors.IdRequired;

            if(String.IsNullOrWhiteSpace(firstName))
                return EmployeeErrors.FirstNameRequired;

            if (String.IsNullOrWhiteSpace(lastName))
                return EmployeeErrors.LastNameRequired;

            if(!Enum.IsDefined(role))
                return EmployeeErrors.RoleInvalid;


            return new Employee(id, firstName, lastName, role);
        }

      
    }
}
