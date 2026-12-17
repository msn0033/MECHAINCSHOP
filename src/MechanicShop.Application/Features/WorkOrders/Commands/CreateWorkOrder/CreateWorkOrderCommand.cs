using MechanicShop.Application.Features.WorkOrders.Dtos;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.WorkOrders.Commands.CreateWorkOrder
{
    public sealed record CreateWorkOrderCommand(
        Spot Spot,
        Guid VehicleId,
        DateTimeOffset startAt,
        List<Guid> RepairTaskIds,
        Guid? LaborId
        ) : IRequest<Result<WorkOrderDto>>;


    }
