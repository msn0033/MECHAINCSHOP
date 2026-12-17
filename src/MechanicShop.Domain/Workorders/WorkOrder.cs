using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Customers.Vehicles;
using MechanicShop.Domain.Employees;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.Workorders.Billing;
using MechanicShop.Domain.Workorders.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Workorders
{
    public sealed class WorkOrder : AuditableEntity
    {
        public Guid VehicleId { get; }
        public DateTimeOffset StartAtUtc { get; private set; }
        public DateTimeOffset EndAtUtc { get; private set; }
        public Guid LaborId { get; private set; }
        public Spot Spot { get; private set; }
        public WorkOrderState State { get; set; }

        public Employee? Labor { get; set; }
        public Vehicle? Vehicle { get; set; }

        public Invoice? Invoice { get; set; }

        //Discount
        public DiscountType? DiscountTypeApplied { get; private set; }
        public decimal ? DiscountValue { get; private set; }
        public decimal ? DiscountAmount { get; private set; }

        public decimal? Tax { get; private set; }
        public decimal? TotalPartsCost => _repairTasks.SelectMany(rt => rt.Parts).Sum(p => p.Cost);
        public decimal? TotalLaborCost => _repairTasks.Sum(rt => rt.LaborCost);
        public decimal? Total => (TotalPartsCost ?? 00) + (TotalLaborCost ?? 00);


        private readonly List<RepairTask> _repairTasks = [];
        public IEnumerable<RepairTask> RepairTasks => _repairTasks.AsReadOnly();

        private WorkOrder()
        {

        }
        private WorkOrder(Guid id, Guid laborId, Guid vehicleId, DateTimeOffset startAt, DateTimeOffset endAt, Spot spot, WorkOrderState state, List<RepairTask> repairTasks) : base(id)
        {
            LaborId = laborId;
            VehicleId = vehicleId;
            StartAtUtc = startAt;
            EndAtUtc = endAt;
            Spot = spot;
            State = state;
            _repairTasks = repairTasks;

        }

        public static Result<WorkOrder> Create(Guid id, Guid laborId, Guid vehicleId, DateTimeOffset startAt, DateTimeOffset endAt, Spot spot, WorkOrderState state, List<RepairTask> repairTasks)
        {
            if (id == Guid.Empty)
                return WorkOrderErrors.WorkOrderIdRequired;

            if (vehicleId == Guid.Empty)
                return WorkOrderErrors.VehicleIdRequired;
            if (laborId == Guid.Empty)
                return WorkOrderErrors.LaborIdRequired;

            if (repairTasks == null || repairTasks.Count == 0)
                return WorkOrderErrors.RepairTasksRequired;

            if (endAt <= startAt)
                return WorkOrderErrors.InvalidTiming;

            if (!Enum.IsDefined(spot))
                return WorkOrderErrors.SpotInvalid;

            return new WorkOrder(id, laborId, vehicleId, startAt, endAt, spot, state, repairTasks);
        }

        public bool IsEditable => State is not (WorkOrderState.Completed or WorkOrderState.Cancelled or WorkOrderState.InProgress);

        public Result<Updated> AddRepairTask(RepairTask repairTask)
        {
            if (!IsEditable)
                return WorkOrderErrors.Readonly;

            if (_repairTasks.Any(r => r.Id == repairTask.Id))
                return WorkOrderErrors.RepairTaskAlreadyAdded;

            _repairTasks.Add(repairTask);
            return Result.Updated;
        }

        public Result<Updated> UpdateTiming(DateTimeOffset startAt, DateTimeOffset endAt)
        {
            if (!IsEditable)
                return WorkOrderErrors.TimingReadonly(Id.ToString(), State);
            if (endAt <= startAt)
                return WorkOrderErrors.InvalidTiming;
            StartAtUtc = startAt;
            EndAtUtc = endAt;

            return Result.Updated;
        }

        public Result<Updated> UpdateLabor(Guid laborId)
        {
            if (!IsEditable)
                return WorkOrderErrors.Readonly;

            if (laborId == Guid.Empty)
                return WorkOrderErrors.LaborIdEmpty(Id.ToString());

            LaborId = laborId;

            return Result.Updated;


        }

        public Result<Updated> UpdateState(WorkOrderState newState)
        {
            if (!CanTransitionTo(newState))
                return WorkOrderErrors.InvalidStateTransition(State, newState);

            State = newState;

            return Result.Updated;
        }
        public bool CanTransitionTo(WorkOrderState newStatus)
        {
            return (State, newStatus) switch
            {
                (WorkOrderState.Scheduled, WorkOrderState.InProgress) => true,
                (WorkOrderState.InProgress, WorkOrderState.Completed) => true,
                (_, WorkOrderState.Cancelled) when State != WorkOrderState.Completed => true,
                _ => false
            };

        }
        public Result<Updated> Cancle()
        {
            if (!CanTransitionTo(WorkOrderState.Cancelled))
                return WorkOrderErrors.InvalidStateTransition(State, WorkOrderState.Cancelled);

            State = WorkOrderState.Cancelled;

            return Result.Updated;

        }

        public Result<Updated> ClearRepairTask()
        {
            if (!IsEditable)
                return WorkOrderErrors.Readonly;

            _repairTasks.Clear();

            return Result.Updated;
        }

        public Result<Updated> Update (Spot spot)
        {
            if(!IsEditable)
                return WorkOrderErrors.Readonly;

            if(!Enum.IsDefined(spot))
                return WorkOrderErrors.SpotInvalid;

            Spot = spot;
            return Result.Updated;
        }
    }
}
  
