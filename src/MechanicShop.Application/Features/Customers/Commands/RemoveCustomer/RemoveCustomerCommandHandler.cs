using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MechanicShop.Application.Features.Customers.Commands.RemoveCustomer
{
    public class RemoveCustomerCommandHandler : IRequestHandler<RemoveCustomerCommand, Result<Deleted>>
    {
        private readonly ILogger<RemoveCustomerCommandHandler> _logger;
        private readonly IAppDbContext _context;
        private readonly HybridCache _cache;
        public RemoveCustomerCommandHandler(
            ILogger<RemoveCustomerCommandHandler> logger,
            IAppDbContext context,
            HybridCache cache)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache;
        }

        public async Task<Result<Deleted>> Handle(RemoveCustomerCommand command, CancellationToken ct)
        {
            var customer = await _context.Customers
                .FindAsync(command.CustomerId);

            if ((customer is null))
            {
                _logger.LogWarning("Customer with id {CustomerId} not found", command.CustomerId);
                return ApplicationErrors.CustomerNotFound;
            }
            var hasAssociatedWorkOrders = await _context.WorkOrders
                .Include(x => x.Vehicle)
                .Where(x => x.Vehicle != null)
                .AnyAsync(x => x.Vehicle!.CustomerId == command.CustomerId);

            if (hasAssociatedWorkOrders)
            {
                _logger.LogWarning("Customer {CustomerId} cannot be deleted because they have associated work orders (past, scheduled, or in-progress).", command.CustomerId);
                return CustomerErrors.CannotDeleteCustomerWithWorkOrders;
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync(ct);
            await _cache.RemoveByTagAsync($"Customer", ct);
            _logger.LogInformation("Customer with id {CustomerId} removed successfully", command.CustomerId);


            return Result.Deleted;

        }
    }
}
