using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers.Vehicles;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace MechanicShop.Domain.Customers
{
    public sealed class Customer : AuditableEntity
    {
        public string? Name { get; private set; }
        public string? PhoneNumber { get; private set; }
        public string? Email { get; private set; }

        private readonly List<Vehicle> _vehicles = [];
        public IEnumerable<Vehicle> Vehicles => _vehicles.AsReadOnly();
        private Customer()
        {

        }
        private Customer(Guid id, string name, string phoneNumber,
                          string email, List<Vehicle> vehicles)
            : base(id)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            Email = email;
            _vehicles = vehicles;
        }

        public static Result<Customer>
            Create(Guid id, string name, string phoneNumber,
                   string email, List<Vehicle> vehicles)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return CustomerErrors.NameRequired;
            }
            if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
            {
                return CustomerErrors.InvalidPhoneNumber;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return CustomerErrors.EmailRequired;
            }

            try
            {
                _ = new MailAddress(email);

            }
            catch (Exception)
            {

                return CustomerErrors.EmailInvalid;
            }

            return new Customer(id, name.Trim(), phoneNumber, email, vehicles);

        }

        public Result<Updated> Update(string name, string phoneNumber, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return CustomerErrors.NameRequired;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return CustomerErrors.EmailInvalid;
            }
            if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\?+\d{7,15}$"))
            {
                return CustomerErrors.InvalidPhoneNumber;
            }

            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;

            return Result.Updated;

        }

        public Result<Updated> UpsertParts(List<Vehicle> incomingVehicle)
        {
            _vehicles.RemoveAll(existing => incomingVehicle.All(incoming => incoming.Id != existing.Id));

            foreach (var incoming in incomingVehicle)
            {
                var extising = _vehicles.FirstOrDefault(v => v.Id == incoming.Id);
                if (extising is null)
                {
                    _vehicles.Add(incoming);
                }
                else
                {
                    var updateVechicleResult = extising.Update(
                            incoming.Make ?? string.Empty,
                            incoming.Model ?? string.Empty,
                            incoming.Year,
                            incoming.LicensePlate ?? string.Empty);

                    if (updateVechicleResult.IsError)
                    {
                        return updateVechicleResult.Errors;
                    }
                }
            }
            return Result.Updated;
        }
    }
}
