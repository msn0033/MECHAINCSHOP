using MechanicShop.Domain.Workorders.Billing;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Common.Interfaces
{
    public interface IInvoicePdfGenerator
    {
        byte[] Generate(Invoice invoice);
    }
}
