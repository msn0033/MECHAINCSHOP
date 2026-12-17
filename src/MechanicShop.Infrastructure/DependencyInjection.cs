using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Infrastructure.BackgroundJobs;
using MechanicShop.Infrastructure.Data;
using MechanicShop.Infrastructure.Data.Interceptors;
using MechanicShop.Infrastructure.Identity;
using MechanicShop.Infrastructure.Identity.Policies;
using MechanicShop.Infrastructure.RealTime;
using MechanicShop.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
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


            // تسجيل معترض التدقيق
            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();


            // Register EF Core database context
            // تسجيل سياق قاعدة البيانات باستخدام Entity Framework Core
            services.AddDbContext<AppDbContext>((provider, options) => 
            {
                // Register all SaveChanges interceptors to monitor or modify database save operations
                // إضافة جميع المعترضات لمراقبة أو تنفيذ عمليات إضافية عند حفظ التغييرات
                options.AddInterceptors(provider.GetServices<ISaveChangesInterceptor>());

                // Configure SQL Server as the database provider using the connection string
                // تحديد SQL Server كمزود لقاعدة البيانات باستخدام سلسلة الاتصال
                options.UseSqlServer(connectionString);
              
            });

            //DI -> IAppDbContext in Application
            // تسجيل واجهة IAppDbContext التابعة لطبقة Application
            // وربطها بالتنفيذ AppDbContext المسجل مسبقاً في Dependency Injection
            // لضمان استخدام نفس النسخة ضمن نطاق الطلب الواحد (Scoped)
            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
          
            // Create Opbject 
            services.AddScoped<ApplicationDbContextInitialiser > ();

            // Register Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                var jwtSettings = configuration.GetSection("JwtSettings");
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings["Secret"]!))
                };

            });

            // Register Identity Core
            services.AddIdentityCore<AppUser>(options=>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequiredUniqueChars = 1;
                options.SignIn.RequireConfirmedAccount = false;
            }).AddRoles<IdentityRole>()
              .AddEntityFrameworkStores<AppDbContext>();
          
            // Register Authorization Handlers
            services.AddScoped<IAuthorizationHandler, LaborAssignedHandler>();
           
            // Add Authorization Policies
            services.AddAuthorizationBuilder()
                .AddPolicy("ManagerOnly", policy => policy.RequireRole("Manager"))
                .AddPolicy("SelfScopedWorkOrderAccess", policy =>
                policy.Requirements.Add(new LaborAssignedRequirement()));
           
            //Register Services
            services.AddTransient<IIdentityService, IdentityService>();

            // Register Cache
            services.AddHybridCache(options => options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(10),// L2 ,L3
                LocalCacheExpiration = TimeSpan.FromSeconds(30), // L1
            });

            // Register Work Order Policy
            services.AddScoped<IWorkOrderPolicy, WorkOrderPolicy>();
            // Register Token Provider
            services.AddScoped<ITokenProvider, TokenProvider>();
            // Register PDF Generator Service
            services.AddScoped<IInvoicePdfGenerator, InvoicePdfGenerator>();
            // Register Email Service
            services.AddScoped<INotificationService, NotificationService>();
            // Register SignalR Work Order Notifier
            services.AddScoped<IWorkOrderNotifier, SignalRWorkOrderNotifier>();
            // Register Background Jobs
            services.AddHostedService<OverdueBookingCleanupService>();
            return services;
        }
    }
}
