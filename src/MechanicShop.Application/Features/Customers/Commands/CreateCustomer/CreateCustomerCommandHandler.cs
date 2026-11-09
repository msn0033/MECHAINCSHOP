using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MechanicShop.Application.Features.Customers.Commands.CreateCustomer
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Result<CustomerDto>>
    {
        private readonly ILogger<CreateCustomerCommandHandler> _logger;
        private readonly IAppDbContext _context;
        private readonly HybridCache _cache;

        public CreateCustomerCommandHandler(
            ILogger<CreateCustomerCommandHandler> logger,
            IAppDbContext context,
            HybridCache cache)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<Result<CustomerDto>> Handle(CreateCustomerCommand command, CancellationToken ct)
        {
            var email = command.Email.Trim().ToLower();
            var exists = await _context.Customers.AnyAsync(
                e => e.Email!.ToLower() == email,
                ct);

            if (exists)
            {
                _logger.LogWarning("Customer with email {Email} already exists.", email);
                return CustomerErrors.CustomerExists;
            }

            List<Vehicle> vehicles = [];
            foreach (var vehicle in command.Vehicles)
            {
                var vechileResult = Vehicle.Create(
                    Guid.NewGuid(),
                    vehicle.Make,
                    vehicle.Model,
                    vehicle.Year,
                    vehicle.LicensePlate
                    );
                if (vechileResult.IsError)
                {
                    return vechileResult.Errors;
                }
                vehicles.Add(vechileResult.Value);

            }

            var customerResult = Customer.Create(
                Guid.NewGuid(),
                command.Name,
                command.PhoneNumber,
                command.Email,
               vehicles
                );

            if (customerResult.IsError)
            {
                return customerResult.Errors;
            }

            await _context.Customers.AddAsync(customerResult.Value, ct);
            await _context.SaveChangesAsync(ct);

            await _cache.RemoveAsync("customers", ct);

            var customer = customerResult.Value;
            _logger.LogInformation("Customer created successfully. Id: {CustomerId}", customer.Id);
            return customer.ToDto();
        }
    }
}
