using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Workorders.Enums
{
    public enum WorkOrderState
    {
        Scheduled,
        InProgress,
        Completed,
        Cancelled
    }
}
