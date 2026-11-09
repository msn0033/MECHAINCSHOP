using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Application.Features.RepairTasks.Mappers;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Queries.GetRepairTasks
{
    public class GetRepairTasksQueryHandler(IAppDbContext _context) : IRequestHandler<GetRepairTasksQuery, Result<List<RepairTaskDto>>>
    {
        public async Task<Result<List<RepairTaskDto>>> Handle(GetRepairTasksQuery query, CancellationToken ct)
        {
            var entityes = await _context.RepairTasks
                .Include(rt => rt.Parts)
                .AsNoTracking()
                .ToListAsync(ct);

            return entityes.ToDtos();

        }
    }
}
