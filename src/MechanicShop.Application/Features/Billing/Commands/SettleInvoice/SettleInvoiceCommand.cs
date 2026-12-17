using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Billing.Commands.SettleInvoice
{
    public sealed record SettleInvoiceCommand(Guid InvoiceId)
        : IRequest<Result<Success>>;
}
