using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Mappers
{
    public static class CustomerMapper
    {
        public static CustomerDto ToDto(this Customer entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(entity));

            var dto = new CustomerDto
            {
                CustomerId = entity.Id,
                Name = entity.Name ?? string.Empty,
                PhoneNumber = entity.PhoneNumber ?? string.Empty,
                Email = entity.Email ?? string.Empty,
                //Vehicles = entity.vehicles?.Select(v => v.ToDto()).ToList() ?? new List<VehicleDto>(),
                Vehicles = entity.Vehicles.ToDtos()
            };
            return dto;
        }

        public static List<CustomerDto> ToDtos(this IEnumerable<Customer> entity)
        {

            ArgumentNullException.ThrowIfNull(entity, nameof(entity));

            return [.. entity?.Select(e => e.ToDto()) ?? []];

        }


        public static VehicleDto ToDto(this Vehicle entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(entity));

            var dto = new VehicleDto(
                entity.Id,
                entity.Make ?? string.Empty,
                entity.Model ?? string.Empty,
                entity.Year,
                entity.LicensePlate ?? string.Empty
            );
            return dto;
        }

        public static List<VehicleDto> ToDtos(this IEnumerable<Vehicle> entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(entity));

            ; return [.. entity?.Select(e => e.ToDto()) ?? []];
        }
    }
}
