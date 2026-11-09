using MechanicShop.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Commands.CreateRepairTask
{
    public sealed record CreateRepairTaskPartCommand(
        string Name,
        decimal Cost,
        int Quantity)
        : IRequest<Result<Success>>
    {
    }
}
