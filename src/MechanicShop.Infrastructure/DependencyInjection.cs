using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Infrastructure.BackgroundJobs;
using MechanicShop.Infrastructure.Data;
using MechanicShop.Infrastructure.Data.Interceptors;
using MechanicShop.Infrastructure.Identity;
using MechanicShop.Infrastructure.Identity.Policies;
using MechanicShop.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddSingleton(TimeProvider.System);


            //connection String
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            ArgumentNullException.ThrowIfNull(connectionString);

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();


            // Rigister EFCore
            services.AddDbContext<AppDbContext>((provider, options) => 
            {
                options.AddInterceptors(provider.GetServices<ISaveChangesInterceptor>());
                options.UseSqlServer(connectionString);
              
            });

            //DI -> IAppDbContext in Application
            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
          
            // Create Opbject 
            services.AddScoped<ApplicationDbContextInitialiser > ();



            services.AddTransient<IIdentityService, IdentityService>();

            services.AddScoped<IAuthorizationHandler, LaborAssignedHandler>();

            services.AddAuthorizationBuilder()
                .AddPolicy("ManagerOnly", policy => policy.RequireRole("Manager"))
                .AddPolicy("SelfScopedWorkOrderAccess", policy =>
                policy.Requirements.Add(new LaborAssignedRequirement()));



            services.AddScoped<IWorkOrderPolicy, WorkOrderPolicy>();
            services.AddScoped<ITokenProvider, TokenProvider>();
            services.AddScoped<IInvoicePdfGenerator, InvoicePdfGenerator>();
            services.AddScoped<INotificationService, NotificationService>();

            services.AddHostedService<OverdueBookingCleanupService>();
            return services;
        }
    }
}
