using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders.Enums;
using MechanicShop.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace MechanicShop.Infrastructure.Services
{
    public class WorkOrderPolicy(
        IOptions<AppSettings> options,
        IAppDbContext _context)
        : IWorkOrderPolicy
    {
        private readonly AppSettings _appSettings = options.Value;
        //إذا كان المكان مشغولًا خلال الفترة المطلوبة، تُرجع خطأ Conflict.
        //إذا كان المكان متاحًا، تُرجع Result.Success.
        //يمكنها استثناء أمر عمل محدد عند تعديل حجز موجود.
        //باختصار: تتأكد من توفر المكان قبل إنشاء الحجز أو تعديله، لكنها لا تنفّذ الحجز بنفسها.
        public async Task<Result<Success>> CheckSpotAvailabilityAsync(Spot spot, DateTimeOffset startAt, DateTimeOffset endAt, Guid? excludeWorkOrderId = null, CancellationToken ct = default)
        {
            var isOccupied = await _context.WorkOrders.AnyAsync(
                a =>
                a.Spot == spot &&
                a.StartAtUtc < endAt &&
                a.EndAtUtc > startAt &&
                (!excludeWorkOrderId.HasValue || a.Id != excludeWorkOrderId.Value), ct);

            return isOccupied
                ? Error.Conflict("MechanicShop_Spot_Full", "The selected time slot is unavailable for the requested services.")
                : Result.Success;
        }


        //إذا كان العامل مشغولًا خلال هذه الفترة، ترجع الدالة true.
        //إذا لم يكن لديه أي أمر عمل متداخل، ترجع false.
        public async Task<bool> IsLaborOccupied(Guid laborId, Guid excludedWorkOrederId, DateTimeOffset StartAt, DateTimeOffset endAt)
        {
            return await _context.WorkOrders.AnyAsync(a =>
            a.LaborId == laborId &&
            a.Id != excludedWorkOrederId &&
            a.StartAtUtc < endAt &&
            a.EndAtUtc > StartAt);
        }

        public bool IsOutSideOperatingHours(DateTimeOffset startAt, TimeSpan duration)
        {
            var opening = startAt.Date.Add(_appSettings.OpeningTime.ToTimeSpan());
            var closing = startAt.Date.Add(_appSettings.ClosingTime.ToTimeSpan());
            var endAt = startAt + duration;

            return startAt < opening || endAt > closing;

        }

        public async Task<bool> IsVehicleAlreadyScheduled(Guid vehicleId, DateTimeOffset startAt, DateTimeOffset endAt, Guid? excludeWorkOrderId = null)
        {
            //var vechile = await _context.WorkOrders
            //    .Where(w =>
            //           w.VehicleId == vehicleId &&
            //            (excludeWorkOrderId == null || w.Id != excludeWorkOrderId) &&
            //             w.StartAtUtc < endAt &&
            //             w.EndAtUtc > startAt)
            //    .ToListAsync();

            return await _context.WorkOrders
                .AnyAsync(a =>
                            a.VehicleId == vehicleId &&
                            (excludeWorkOrderId == null || a.Id != excludeWorkOrderId) &&
                            a.StartAtUtc < endAt &&
                            a.EndAtUtc > startAt);
        }

        public Result<Success> ValidteMinimumRequirement(DateTimeOffset startAt, DateTimeOffset endAt)
        {
            if ((endAt - startAt) < TimeSpan.
                  FromMinutes(_appSettings.MinimumAppointmentDurationInMinutes))
            {
                return Error.Conflict("WorkOrder_TooShort",
                $"WorkOrder duration must be at least {_appSettings.MinimumAppointmentDurationInMinutes} minutes.");

            }

            return Result.Success;
        }
    }
}
