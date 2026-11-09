using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Scheduling.Dtos;
using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Scheduling.Queries.GetDailySchedule
{
    public sealed record GetDailyScheduleQuery(
        TimeZoneInfo TimeZone,
        DateOnly ScheduleDate,
        Guid? LaberId = null) : ICachedQuery<Result<ScheduleDto>>
    {
        public string CacheKey => $"Work-order:{ScheduleDate:yyyy-MM-dd}:labor={LaberId?.ToString() ?? "-"}";

        public string[] Tags => ["Work-order"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
