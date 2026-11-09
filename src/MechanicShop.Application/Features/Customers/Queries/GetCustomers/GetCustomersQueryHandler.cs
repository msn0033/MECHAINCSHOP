using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Application.Features.Customers.Mappers;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomers
{
    public  class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, Result<List<CustomerDto>>>
    {
        private readonly IAppDbContext _context;
      
        public GetCustomersQueryHandler(IAppDbContext context)
        {
            _context = context;
        }
        public async Task<Result<List<CustomerDto>>> Handle(GetCustomersQuery request, CancellationToken ct)
        {
            var customers =await _context.Customers
                .Include(x => x.Vehicles)
                .AsNoTracking()
                .ToListAsync(ct);

            return customers.ToDtos();
        }
    }
}
