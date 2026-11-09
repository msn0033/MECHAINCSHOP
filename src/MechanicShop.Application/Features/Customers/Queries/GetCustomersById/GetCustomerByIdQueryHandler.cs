using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomersById
{
    public class GetCustomerByIdQueryHandler (IAppDbContext _context,ILogger<GetCustomerByIdQuery>_logger): IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
    {
        public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery request, CancellationToken ct)
        {
            var customer= await _context.Customers
                .AsNoTracking()
                .Include(v=>v.Vehicles)
                .FirstOrDefaultAsync(c=>c.Id == request.CustomerId,ct);

            if(customer is null)
            {
                _logger.LogWarning("Customer with id {CustomerId} was not found", request.CustomerId);

                return Error.NotFound(
                    code : "Customer_NotFound", 
                    description: $"Customer with id '{request.CustomerId}' was not found");
            }
            return customer!.ToDto();
        }
    }
}
