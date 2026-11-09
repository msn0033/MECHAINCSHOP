using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Dashboard.Dtos;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Workorders.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Dashboard.Queries.GetWorkOrderStats
{
    public class GetWorkOrderStatsQueryHandler(IAppDbContext _context) : IRequestHandler<GetWorkOrderStatsQuery, Result<TodayWorkOrderStatsDto>>
    {
        public async Task<Result<TodayWorkOrderStatsDto>> Handle(GetWorkOrderStatsQuery request, CancellationToken ct)
        {
            var start = request.Date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var end = request.Date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

            var query = _context.WorkOrders
                .Include(w => w.Vehicle)
                .Include(w => w.RepairTasks).ThenInclude(rt => rt.Parts)
                .Include(w => w.Invoice)
                .Where(w => w.StartAtUtc >= start && w.StartAtUtc < end);

            var totalWorkOrders = await query.CountAsync(ct);

            if (totalWorkOrders == 0)
            {
                return new TodayWorkOrderStatsDto
                {
                    Date = request.Date,
                    totalWorkOrders = 0,
                    Scheduled = 0,
                    Completed = 0,
                    Cancelled = 0,
                    TotalRevenue = 0,
                    TotalLaborCost = 0,
                    TotalPartsCost = 0,
                    UniqueCustomers = 0,
                    UniqueVehicles = 0
                };
            }


            var starts = await query.ToListAsync(ct);
            var totalRevenue = starts.Sum(x => x.Invoice?.Total ?? 0);
            var totalPartCost = starts.Where(x => x.Invoice != null).Sum(x => x.TotalPartsCost ?? 0);
            var totalLaborCost = starts.Where(x => x.Invoice != null).Sum(x => x.TotalLaborCost ?? 0);
            var uniqueVehicles = starts.Select(x => x.VehicleId).Distinct().Count();
            var uniqueCutsomer = starts.Select(x => x.Vehicle!.CustomerId).Distinct().Count();

            var netprofit = totalRevenue - totalPartCost - totalLaborCost;

            return new TodayWorkOrderStatsDto
            {
                Date = request.Date,
                totalWorkOrders = totalWorkOrders,
                Scheduled = starts.Count(x => x.State == WorkOrderState.Scheduled),
                InProgress = starts.Count(x => x.State == WorkOrderState.InProgress),
                Completed = starts.Count(x => x.State == WorkOrderState.Completed),
                Cancelled = starts.Count(x => x.State == WorkOrderState.Cancelled),
                TotalRevenue = totalRevenue,
                TotalPartsCost = totalPartCost,
                TotalLaborCost = totalLaborCost,
                UniqueVehicles = uniqueVehicles,
                UniqueCustomers = uniqueCutsomer,
                NetProfit = netprofit,
                ProfitMargin = totalRevenue > 0 ? (netprofit / totalRevenue) * 100 : 0,
                CompletionRate = totalWorkOrders > 0 ? ((decimal)starts.Count(x => x.State == WorkOrderState.Completed) / totalWorkOrders) * 100 : 0,
                AverageRevenuePerOrder = totalWorkOrders > 0 ? totalRevenue / totalWorkOrders : 0,
                OrdersPerVehicle = uniqueVehicles > 0 ? (decimal)totalWorkOrders / uniqueVehicles : 0,
                PartsCostRatio = totalRevenue > 0 ? (totalPartCost / totalRevenue) * 100 : 0,
                LaborCostRatio = totalRevenue > 0 ? (totalLaborCost / totalRevenue) * 100 : 0,
                CancellationRate = totalWorkOrders > 0 ? ((decimal)starts.Count(x => x.State == WorkOrderState.Cancelled) / totalWorkOrders) * 100 : 0


            };



        }
    }
}
