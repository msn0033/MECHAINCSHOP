using MechanicShop.Application.Common.Errors;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.WorkOrders.Dtos;
using MechanicShop.Application.Features.WorkOrders.Mappers;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.Workorders;
using MechanicShop.Domain.Workorders.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.WorkOrders.Commands.CreateWorkOrder
{
    public sealed class CreateWorkOrderCommandHandler(
        ILogger<CreateWorkOrderCommandHandler> _logger,
        IAppDbContext _Context,
        HybridCache _cache,
        IWorkOrderPolicy _workOrderPolicy
        ) : IRequestHandler<CreateWorkOrderCommand, Result<WorkOrderDto>>
    {
        public async Task<Result<WorkOrderDto>> Handle(CreateWorkOrderCommand command, CancellationToken ct)
        {

            var repairTasks = await _Context.RepairTasks.Where(x => command.RepairTaskIds.Contains(x.Id)).ToListAsync(ct);
            if (repairTasks.Count != command.RepairTaskIds.Count)
            {
                _logger.LogError("Some repair tasks were not found");
                return ApplicationErrors.RepairTaskNotFound;
            }

            var totalEstimatedDuration = repairTasks.Sum(x => (int)x.EstimatedDurationInMins);
            TimeSpan duration = TimeSpan.FromMinutes(totalEstimatedDuration);
            var EndAt = command.startAt.Add(duration);

            if (_workOrderPolicy.IsOutSideOperatingHours(command.startAt, duration))
            {
                _logger.LogError("workOrder time ( {startAt} ? {EndAt} ) is Outside of Store Operating hours", command.startAt, EndAt);
                return ApplicationErrors.WorkOrderOutsideOperatingHour(command.startAt, EndAt);
            }

            var checkMinRequirementResult = _workOrderPolicy.ValidteMinimumRequirement(command.startAt, EndAt);
            if (checkMinRequirementResult.IsError)
            {
                _logger.LogError("WorkOrder duration is shorter than the configured minimum.");
                return checkMinRequirementResult.Errors;
            }
            var checkSpotAvailabilityResult = await _workOrderPolicy.CheckSpotAvailabilityAsync(command.Spot, command.startAt, EndAt, null, ct);
            if (checkSpotAvailabilityResult.IsError)
            {
                _logger.LogError("Spot {spot} is not available ", command.Spot.ToString());
                return checkSpotAvailabilityResult.Errors;
            }

            var vehicle = await _Context.Vehicles.Include(v => v.Customer).FirstOrDefaultAsync(v => v.Id == command.VehicleId, ct);

            if (vehicle is null)
            {
                _logger.LogError("Vehicle {vehicleId} is not found ", command.VehicleId);
                return ApplicationErrors.VehicleNotFound;
            }
            var labor = await _Context.Employees.FindAsync([command.LaborId], ct);
            if (labor is null)
            {
                _logger.LogError("Labor {laborId} is not found ", command.LaborId);
                return ApplicationErrors.LaborNotFound;
            }

            var hasVehicleConflict = await _Context.WorkOrders
                .AnyAsync(
                    w =>
                    w.VehicleId == command.VehicleId &&
                    w.StartAtUtc.Date == command.startAt.Date &&
                    w.StartAtUtc < EndAt &&
                    w.EndAtUtc > command.startAt, ct
                );
            if (hasVehicleConflict)
            {
                _logger.LogError("Vehicle with Id '{VehicleId}' already has an overlapping WorkOrder. ", command.VehicleId);
                return Error.Conflict(
                    code: "WorkOrder_Vehicle_Conflict",
                    description: $"Vehicle with Id '{command.VehicleId}' already has an overlapping WorkOrder.");
            }
            var isLaborOccupied = await _Context.WorkOrders.AnyAsync(
                w =>
                w.LaborId == command.LaborId &&
                w.StartAtUtc.Date == command.startAt.Date &&
                w.StartAtUtc < EndAt &&
                w.EndAtUtc > command.startAt, ct);

            if (isLaborOccupied)
            {
                _logger.LogError("Labor with Id '{LaborId}' is not available during the specified time period. ", command.LaborId);
                return Error.Conflict(
                   code: "Labor_Occupied",
                   description: $"Labor with Id '{command.LaborId}' is already occupied during the requested time.");
            }

            var createWorkOrderResult = WorkOrder.Create(
               Guid.NewGuid(),
               command.LaborId ?? Guid.Empty,
               command.VehicleId,
               command.startAt,
               EndAt,
               command.Spot,
               WorkOrderState.Scheduled,
               repairTasks);

            if (createWorkOrderResult.IsError)
            {
                _logger.LogError("Failed to create WorkOrder: {Errors}", createWorkOrderResult.TopError.Description);
                return createWorkOrderResult.Errors;
            }
            var workOrder = createWorkOrderResult.Value;

            await _Context.WorkOrders.AddAsync(workOrder, ct);
            await _Context.SaveChangesAsync(ct);

            workOrder.Vehicle = vehicle;
            workOrder.Labor = labor;
            _logger.LogInformation("WorkOrder with Id '{WorkOrderId}' created successfully.", workOrder.Id);

            await _cache.RemoveByTagAsync("work-order", ct);

            return workOrder.ToDto();

        }
    }
}
