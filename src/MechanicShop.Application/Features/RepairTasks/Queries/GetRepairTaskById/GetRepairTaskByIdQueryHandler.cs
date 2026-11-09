using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Application.Features.RepairTasks.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Queries.GetRepairTaskById
{
    public class GetRepairTaskByIdQueryHandler(

        ILogger<GetRepairTaskByIdQuery> _logger,
        IAppDbContext _context)
   

        : IRequestHandler<GetRepairTaskByIdQuery, Result<RepairTaskDto>>
    {
        public async Task<Result<RepairTaskDto>> Handle(GetRepairTaskByIdQuery query, CancellationToken ct)
        {
            var entity = await _context.RepairTasks.AsNoTracking()
                .Include(p => p.Parts)
                .FirstOrDefaultAsync(x => x.Id == query.RepairTaskId, ct);

            if (entity is null)
            {
                _logger.LogWarning("Repair task with id {RepairTaskId} was not found", query.RepairTaskId);
                return ApplicationErrors.RepairTaskNotFound;
            }

            return entity.ToDto();

        }
    }
}
