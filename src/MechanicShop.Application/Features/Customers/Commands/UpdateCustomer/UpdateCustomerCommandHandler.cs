using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers.Vehicles;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Commands.UpdateCustomer
{
    public sealed class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, Result<Updated>>
    {
        private readonly ILogger<UpdateCustomerCommandHandler> _logger;
        private readonly IAppDbContext _context;
        private readonly HybridCache _cache;
        public UpdateCustomerCommandHandler( 
            ILogger<UpdateCustomerCommandHandler> logger,
            IAppDbContext context,
            HybridCache cache)
        {
            _logger=logger?? throw new ArgumentNullException(nameof(logger));
            _context=context?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));

        }
        public async Task<Result<Updated>> Handle(UpdateCustomerCommand request, CancellationToken ct)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(e => e.Id == request.CustomerId, ct);
            if(customer ==null)
            {
                _logger.LogWarning("Customer with ID {CustomerId} not found.", request.CustomerId);
                return ApplicationErrors.CustomerNotFound;
            }

            List<Vehicle> incomingVehicles = [];

            foreach (var vehicle in request.Vehicles)
            {
                var VehicleId = vehicle.VehicleId ?? Guid.NewGuid();

                var vehicleResult= Vehicle.Create(VehicleId, vehicle.Make, vehicle.Model, vehicle.Year, vehicle.LicensePlate);
                if(vehicleResult.IsError)
                {
                    return vehicleResult.Errors;
                }
                incomingVehicles.Add
                    (vehicleResult.Value);
            }
            var customerUpdateResult=customer.Update(request.Name, request.PhoneNumber, request.Email);
            if (customerUpdateResult.IsError)
            {
                return customerUpdateResult.Errors;
            }
            var upsertPartsResult = customer.UpsertParts(incomingVehicles);
            if(upsertPartsResult.IsError)
            {
                return upsertPartsResult.Errors;
            }

            await _context.SaveChangesAsync(ct);
            await _cache.RemoveByTagAsync("customer", ct);

            return Result.Updated;

        }
    }
}
