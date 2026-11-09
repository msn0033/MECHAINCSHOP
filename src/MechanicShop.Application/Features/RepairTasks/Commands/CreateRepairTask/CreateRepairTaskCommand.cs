using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Enums;
using MechanicShop.Domain.RepairTasks.Parts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask
{
    public sealed record CreateRepairTaskCommand(string Name, decimal LaborCost,
        RepairDurationInMinutes RepairDurationInMinutes, List<CreateRepairTaskPartCommand> Parts)
        : IRequest<Result<RepairTaskDto>>;
    
}
