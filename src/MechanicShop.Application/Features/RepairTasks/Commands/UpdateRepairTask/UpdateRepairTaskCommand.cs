using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Commands.UpdateRepairTask
{
    public sealed record UpdateRepairTaskCommand
        (
            Guid RepairTaskId,
            string Name,
            decimal LaborCost,
            RepairDurationInMinutes EstimatedDurationInMins,
            List<UpdateRepairTaskPartCommand> Parts
        ) 
        : IRequest<Result<Updated>>;
    
    
}
