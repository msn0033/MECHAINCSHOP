using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.RepairTasks.Dtos;
using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.RepairTasks.Queries.GetRepairTasks
{
    public class GetRepairTasksQuery : ICachedQuery<Result<List<RepairTaskDto>>>
    {
        public string CacheKey => "repair-tasks";

        public string[] Tags => ["repair-tasks"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
