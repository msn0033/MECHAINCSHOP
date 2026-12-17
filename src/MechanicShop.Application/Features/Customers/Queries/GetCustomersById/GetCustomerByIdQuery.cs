using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Customers.Dtos;
using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Queries.GetCustomersById
{
    public sealed record GetCustomerByIdQuery(Guid CustomerId)
        : ICachedQuery<Result<CustomerDto>>
    {
        public string CacheKey => $"customer_{CustomerId}";
        public string[] Tags => ["customer"];
        public TimeSpan Expiration => TimeSpan.FromMinutes(5);
    }
}
