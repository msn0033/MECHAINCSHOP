using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Queries.GetInvoiceById
{
    public sealed record GetInvoiceByIdQuery(Guid invoiceId)
        : ICachedQuery<Result<InvoiceDto>>
    {
        public string CacheKey => $"invoice_{invoiceId}";

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
        public string[] Tags => ["invoice"];

       
    }
}
