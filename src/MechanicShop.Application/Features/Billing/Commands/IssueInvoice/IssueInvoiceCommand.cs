using MechanicShop.Application.Features.Billing.Dtos;
using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Commands.IssueInvoice
{
    public sealed record IssueInvoiceCommand(Guid workOrderId) : IRequest<Result<InvoiceDto>>;

}