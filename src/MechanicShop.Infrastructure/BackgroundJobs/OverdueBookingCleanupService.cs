using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Workorders.Enums;
using MechanicShop.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure.BackgroundJobs
{
    public class OverdueBookingCleanupService(
        //خدمة تنظيف الحجوزات المتأخرة

        ILogger<OverdueBookingCleanupService> _logger,
        IServiceScopeFactory _serviceScopeFactory,
        IOptions<AppSettings> options,
        TimeProvider _timeProvider) : BackgroundService
    {
        private readonly AppSettings _appSettings = options.Value;
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(_appSettings.OverdueBookingCleanupFrequencyMinutes));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                _logger.LogInformation("Checking overdue work orders at {Now}", _timeProvider.GetUtcNow());
                try
                {
                    using var scop = _serviceScopeFactory.CreateScope();
                    var db = scop.ServiceProvider.GetRequiredService<IAppDbContext>();
                    var cutoff = _timeProvider.GetUtcNow().AddMinutes(_appSettings.BookingCancellationThresholdMinutes);
                    var overdue = await db.WorkOrders
                        .Where(w => w.State == WorkOrderState.Scheduled && w.StartAtUtc <= cutoff)
                        .ToListAsync(stoppingToken);
                    if (overdue.Count > 0)
                    {
                        foreach (var wo in overdue)
                        {
                            var result = wo.Cancle();
                            if (result.IsError)
                            {
                                _logger.LogWarning("Failed to Cancle WorkOrder {Id} : {Error}", wo.Id, result.Errors);
                            }
                        }
                        await db.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation("Cancle {Count} overdue work orders : {Ids}", overdue.Count, overdue.Select(x => x.Id));
                    }
                    else
                    {
                        _logger.LogInformation("No overdue work orders found. ");
                    }

                }
                catch (Exception ex)
                {

                    _logger.LogError(ex, "Error cleaning up overdue work orders.");
                }
            }

        }
    }
}
