using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomers
{
    public sealed record GetCustomersQuery
          :ICachedQuery<Result<List<CustomerDto>>>
    {
        public string CacheKey => "customers";
        public string[] Tags => ["customers"];
        public TimeSpan Expiration => TimeSpan.FromMinutes(5);
    }
}
