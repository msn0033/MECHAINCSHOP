using FluentValidation;
using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Commands.RemoveRepairTask
{
    public class RemoveRepairTaskCommandHandler(
        ILogger<RemoveRepairTaskCommandHandler> _logger,
        IAppDbContext _context,
        HybridCache _cache)
        : IRequestHandler<RemoveRepairTaskCommand, Result<Deleted>>
    {
        public async Task<Result<Deleted>> Handle(RemoveRepairTaskCommand command, CancellationToken ct)
        {
            var entity = await _context.RepairTasks
                .FindAsync([command.RepairTaskId], ct);
            if (entity is null)
            {
                _logger.LogWarning("RepairTask {RepairTaskId} not found for deletion.", command.RepairTaskId);
                return ApplicationErrors.RepairTaskNotFound;

            }

            var isInUse = await _context.WorkOrders.AsNoTracking()
                 .SelectMany(x => x.RepairTasks)
                 .AnyAsync(rt => rt.Id == command.RepairTaskId);

            if (isInUse)
            {
                _logger.LogWarning("RepairTask {RepairTaskId} cannot be deleted — in use by work orders.", command.RepairTaskId);
                return RepairTaskErrors.InUse;
            }

            _context.RepairTasks.Remove(entity);
            await _context.SaveChangesAsync(ct);
            await _cache.RemoveByTagAsync("repair-task");
            _logger.LogInformation("RepairTask {RepairTaskId} deleted successfully.", command.RepairTaskId);
            return Result.Deleted;
        }
    }
}
