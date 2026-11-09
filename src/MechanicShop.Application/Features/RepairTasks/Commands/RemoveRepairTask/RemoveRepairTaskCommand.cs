using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Commands.RemoveRepairTask
{
    public record RemoveRepairTaskCommand(Guid RepairTaskId) : IRequest<Result<Deleted>>;
    
}
