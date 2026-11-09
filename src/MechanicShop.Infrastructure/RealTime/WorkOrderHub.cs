using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.RealTime
{
    public class WorkOrderHub : Hub
    {
        public const string HubUrl = "/hubs/workorders";
    }
}
