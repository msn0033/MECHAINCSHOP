using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Common.Interfaces
{
    public interface IWorkOrderPolicy
    {
        bool IsOutSideOperatingHours(DateTimeOffset startAt, TimeSpan duration);
        Task<bool> IsLaborOccupied(Guid laborid, Guid ExcludedWorkOrederId, DateTimeOffset StartAt, DateTimeOffset endAt);
        Task<bool> IsVehicleAlreadyScheduled(Guid vehicleId, DateTimeOffset startAt, DateTimeOffset endAt, Guid? excludeWorkOrderId = null);
        Task<Result<Success>> CheckSpotAvailabilityAsync(Spot spot, DateTimeOffset srartAt, DateTimeOffset endAt,
            Guid? excludeWorkOrderId = null, CancellationToken ct = default);
        Result<Success> ValidteMinimumRequirement(DateTimeOffset startAt, DateTimeOffset endAt);

    }

    /*
     ووظيفته تجميع قواعد العمل Business Rules الخاصة بالـ WorkOrder في مكان واحد.

بمعنى أبسط:
قبل ما النظام يسمح بإنشاء أو تعديل WorkOrder، هذه الدوال تسأل:

هل وقت العمل مسموح؟
هل الميكانيكي مشغول؟
هل السيارة محجوزة؟
هل الـ Spot متاح؟
هل الـ WorkOrder يحقق الحد الأدنى من المتطلبات؟
     */
}
