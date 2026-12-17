using MechanicShop.Application.Common.Interfaces;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.RealTime
{
    public class SignalRWorkOrderNotifier(IHubContext<WorkOrderHub> _hubContext)
        : IWorkOrderNotifier
    {
        public async Task NotifyWorkOrdersChangedAsync(CancellationToken ct = default)
        {
             await _hubContext.Clients.All.SendAsync("workOrdersChanged", ct);
        }
    }
}
