using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Parts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Commands.UpdateRepairTask
{
    public class UpdateRepairTaskCommandHandler(
        ILogger<UpdateRepairTaskCommand> _logger,
        IAppDbContext _context,
        HybridCache _cache)
        : IRequestHandler<UpdateRepairTaskCommand, Result<Updated>>
    {
        public async Task<Result<Updated>> Handle(UpdateRepairTaskCommand command, CancellationToken ct)
        {
            var entity = await _context.RepairTasks
                .Include(x => x.Parts)
                .FirstOrDefaultAsync(x => x.Id == command.RepairTaskId);
            if (entity is null)
            {
                _logger.LogWarning("RepairTask.NotFound {RepairTaskId} ", command.RepairTaskId);
                return ApplicationErrors.RepairTaskNotFound;
            }
            List<Part> parts = [];
            foreach (var p in command.Parts)
            {
                var partId = p.PartId ?? Guid.NewGuid();
                var partResult = Part.Create(partId, p.Name, p.Cost, p.Quantity);
                if (partResult.IsError)
                {

                    return partResult.Errors;
                }
                parts.Add(partResult.Value);
            }
            var entityUpdateResult = entity.Update(command.Name, command.LaborCost, command.EstimatedDurationInMins);
            if (entityUpdateResult.IsError)
            {
                return entityUpdateResult.Errors;
            }
            var entityUpserResult = entity.UpsertParts(parts);
            if (entityUpserResult.IsError)
            {
                return entityUpserResult.Errors;
            }

            await _context.SaveChangesAsync(ct);
            await _cache.RemoveByTagAsync("repair-task", ct);

            return Result.Updated;
        }
    }
}
