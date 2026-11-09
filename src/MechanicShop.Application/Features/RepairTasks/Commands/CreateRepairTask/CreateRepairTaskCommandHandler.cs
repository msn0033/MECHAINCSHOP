using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Application.Features.RepairTasks.Mappers;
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

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask
{
    public class CreateRepairTaskCommandHandler(
        ILogger<CreateRepairTaskCommandHandler> _logger,
        IAppDbContext _context,
        HybridCache _cache)

        : IRequestHandler<CreateRepairTaskCommand, Result<RepairTaskDto>>
    {
        public async Task<Result<RepairTaskDto>> Handle(CreateRepairTaskCommand command, CancellationToken ct)
        {
            var name_exist = await _context.RepairTasks
                .AnyAsync(x => 
                         EF.Functions
                           .Like(x.Name, command.Name), ct);

            if(name_exist)
            {
                _logger.LogWarning(" RepairTask with Name {Name} already exists.", command.Name);
                return RepairTaskErrors.DuplicateName;
            }

            List<Part> parts = [];
            foreach (var part in command.Parts)
            {
                var partResult = Part.Create(Guid.NewGuid(), part.Name, part.Cost, part.Quantity);
                if(partResult.IsError)
                {
                    return partResult.Errors;
                }
                parts.Add(partResult.Value);

            }
           var repairTaskResult= RepairTask.Create(Guid.NewGuid(),
               command.Name, command.LaborCost, 
               command.RepairDurationInMinutes, parts);
            if(repairTaskResult.IsError)
            {
                return repairTaskResult.Errors;
            }
            await _context.RepairTasks.AddAsync(repairTaskResult.Value,ct);
            await _context.SaveChangesAsync(ct);

            await _cache.RemoveByTagAsync("repairTask");

            var repairTask = repairTaskResult.Value;

            _logger.LogInformation("RepairTask created successfully. Id: {RepairTaskId}", repairTask.Id);

            return repairTask.ToDto();

        }
    }
}
