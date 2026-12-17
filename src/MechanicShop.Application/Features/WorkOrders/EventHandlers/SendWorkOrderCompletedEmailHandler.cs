using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Workorders.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.WorkOrders.EventHandlers
{
    public sealed class SendWorkOrderCompletedEmailHandler(
        INotificationService _notificationService,
        IAppDbContext _context,
        ILogger<SendWorkOrderCompletedEmailHandler> _logger) : INotificationHandler<WorkOrderCompleted>
    {
        public async Task Handle(WorkOrderCompleted notification, CancellationToken ct)
        {
            var workOrder = await _context.WorkOrders
                             .Include(w => w.Vehicle!)
                                .ThenInclude(v => v.Customer)
                                .AsNoTracking()
                                .FirstOrDefaultAsync(w => w.Id == notification.WorkOrderId, ct);
            if(workOrder is null)
            {
                _logger.LogWarning("Work order with ID {WorkOrderId} not found.", notification.WorkOrderId);
                return;
            }

            await _notificationService.SendEmailAsync(workOrder.Vehicle?.Customer?.Email!, ct);
            await _notificationService.SendSmsAsync(workOrder.Vehicle?.Customer?.PhoneNumber!, ct);
        }
    }
}
