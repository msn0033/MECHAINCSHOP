using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Workorders.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.WorkOrders.EventHandlers
{
    public sealed class WorkOrderCollectionModifiedEventHandler(IWorkOrderNotifier _notifier)
        : INotificationHandler<WorkOrderCollectionModified>
    {
        public async Task Handle(WorkOrderCollectionModified notification, CancellationToken ct)
        {
            await _notifier.NotifyWorkOrdersChangedAsync(ct);
        }
    }
}
