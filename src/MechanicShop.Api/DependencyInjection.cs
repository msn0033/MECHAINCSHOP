using Asp.Versioning;
using MechanicShop.Api.Infrastructure;
using MechanicShop.Api.OpenApi.Transformers;
using MechanicShop.Api.Services;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Infrastructure.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.SignalR;


namespace MechanicShop.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection service, IConfiguration config)
        {
            //  Bind AppSettings
            service.Configure<AppSettings>(config.GetSection("AppSettings"));
            // // Configure QuestPDF Community License
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            // Configure custom Problem Details responses
            service.AddCustomProblemDetails()

                    // Register AddExceptionHandling and Configure custom Exception Handling.
                    .AddExceptionHandling()

                    // Register AddApiVersioning and Configure custom API versioning.
                    .AddCustomApiVersioning()

                    // Register API documentation services.
                    // && Configures API documentation generation and access (Swagger/OpenAPI).
                    .AddApiDocumentation()

                    // Register controllers and configure JSON serialization to ignore null properties.
                    .AddControllerWithJsonConfiguration()

                    .AddValidation()
                    // Configure CORS policy using application settings.
                    .AddConfiguredCors(config)

                    // Registers identity infrastructure services required to access
                    // the current authenticated user and HTTP context.
                    .AddIdentityInfrastructure()

                    // Configures rate limiting to control the number of incoming HTTP requests
                    .AddRateLimiter()

                    // Register output caching services to improve application performance.
                    .AddOutputCache()
                  

                    // Register OpenTelemetry services for application performance monitoring, distributed tracing, and metrics collection.
                    .AddAppOpenTelememrty()

                    // Register SignalR services
                    // تسجيل خدمات SignalR لتمكين الاتصال الفوري (Real-Time) بين السيرفر والعملاء
                    .AddSignalR();
                    







            return service;
        }

        // Register AddProblemDetails and Configure custom Problem Details responses
        // تسجيل خدمة Problem Details وتخصيص الاستجابات الخاصة بالأخطاء
        public static IServiceCollection AddCustomProblemDetails(this IServiceCollection services)
        {
            services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            {
                // تعيين مسار الطلب ونوع العملية في خاصية instance
                // مثال: GET /api/work-orders
                // "instance": "GET /api/work-orders"
                context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
                // إضافة معرّف الطلب (Request ID) لتسهيل تتبع الأخطاء وتشخيصها
                // مثال: 0HXYZ123:00000001
                //  "requestId": "0HXYZ123:00000001"
                context.ProblemDetails.Extensions.Add("requestId", context.HttpContext.TraceIdentifier);
            });
            return services;
        }

        // Register AddExceptionHandling and Configure custom Exception Handling
        public static IServiceCollection AddExceptionHandling(this IServiceCollection services)
        {
            // Register GlobalExceptionHandler to handle exceptions globally
            services.AddExceptionHandler<GlobalExceptionHandler>();
            return services;
        }
       
        // Register AddApiVersioning and Configure custom API versioning
        public static IServiceCollection AddCustomApiVersioning(this IServiceCollection services)
        {
            // Configure API versioning
            // إعدادات إدارة إصدارات API
            services.AddApiVersioning(options =>
            {
                // تحديد الإصدار الافتراضي لواجهة API وهو الإصدار 1.0
                options.DefaultApiVersion = new ApiVersion(1, 0);
                // استخدام الإصدار الافتراضي عند عدم تحديد إصدار في الطلب
                options.AssumeDefaultVersionWhenUnspecified = true;
                // إظهار الإصدارات المدعومة والمهملة في ترويسات HTTP Response
                options.ReportApiVersions = true;
                // قراءة إصدار API من عنوان URL
                // مثال: /api/v1/products
                options.ApiVersionReader = new UrlSegmentApiVersionReader();

            })
             // تفعيل دعم إصدار API في Controllers   
             .AddMvc()
            // إضافة مستكشف إصدارات API لدعم أدوات التوثيق مثل Swagger
            .AddApiExplorer(options =>
            {
                // تحديد تنسيق اسم مجموعة الإصدار
                // مثال: v1 أو v1.0
                options.GroupNameFormat = "'v'VVV";
                // استبدال متغير الإصدار في عنوان URL بالإصدار الفعلي
                // مثال: api/v{version}/products يصبح api/v1/products
                options.SubstituteApiVersionInUrl = true;
            });


            return services;
        }

        // Register and configure API documentation services (Swagger and OpenAPI)
        public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
        {
            string[] versions = ["v1"];

            foreach (var version in versions)
            {
                services.AddOpenApi(version, options =>
                {
                    // Versioning config
                    options.AddDocumentTransformer<VersionInfoTransformer>();
                    // Security Scheme config
                    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                    // Security Operation config
                    options.AddOperationTransformer<BearerSecurityOperationTransformer>();
                });

            }
            return services;
        }

        // Register controllers with custom JSON configuration
        public static IServiceCollection AddControllerWithJsonConfiguration(this IServiceCollection services)
        {
            services.AddControllers().AddJsonOptions(options => options
            .JsonSerializerOptions
            // تجاهل الخصائص التي تحتوي على قيم null عند تحويل الكائنات إلى JSON
            .DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);

            return services;
        }
        public static IServiceCollection AddValidation(this IServiceCollection services)
        {

            return services;
        }

        // Configure CORS policy using application settings.  
        public static IServiceCollection AddConfiguredCors(this IServiceCollection services,
            IConfiguration configuration)
        {
            // قراءة إعدادات AppSettings من ملف appsettings.json
            // وتحويلها إلى كائن من النوع AppSettings
            var appSettings = configuration
                .GetSection("AppSettings")
                .Get<AppSettings>()!;

            // تسجيل خدمة CORS وإضافة سياسة جديدة
            // اسم السياسة يتم قراءته من AppSettings
            services.AddCors(options => options.AddPolicy(

                // اسم سياسة CORS
                appSettings.CorsPolicyName,

                // تحديد إعدادات السياسة
                policy => policy

                    // السماح بالاتصال من النطاقات المحددة فقط
                    .WithOrigins(appSettings.AllowedOrigins!)

                    // السماح بجميع أنواع HTTP Headers
                    .AllowAnyHeader()

                    // السماح بجميع أنواع HTTP Methods
                    // مثل GET و POST و PUT و DELETE
                    .AllowAnyMethod()

                    // السماح بإرسال Cookies وبيانات المصادقة
                    // مع الطلبات القادمة من النطاقات المسموح بها
                    .AllowCredentials()
            ));

            // إرجاع services لدعم Method Chaining
            return services;
        }

        /// Registers identity infrastructure services required to access
        /// the current authenticated user and HTTP context.
        public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
        {
            // تسجيل CurrentUser كتنفيذ للواجهة IUser
            // بنطاق Scoped، أي يتم إنشاء نسخة لكل HTTP Request
            services.AddScoped<IUser, CurrentUser>();

            // تسجيل HttpContextAccessor للسماح بالوصول إلى HttpContext
            // من داخل الخدمات والكلاسات خارج Controller
            // مثل معرفة المستخدم الحالي والـ Claims الخاصة به
            services.AddHttpContextAccessor();

            // إرجاع services لدعم Method Chaining
            return services;
        }

        /// Configures rate limiting to control the number of incoming HTTP requests
        public static IServiceCollection AddAppRateLimiting(this IServiceCollection services)
        {
            // تسجيل خدمة تحديد معدل الطلبات (Rate Limiting)
            services.AddRateLimiter(options =>
            {
                // إضافة سياسة تحديد معدل الطلبات باستخدام نافذة منزلقة
                options.AddSlidingWindowLimiter("SlidingWindow", limiterOptions =>
                {
                    // الحد الأقصى للطلبات المسموح بها خلال النافذة الزمنية
                    limiterOptions.PermitLimit = 100;

                    // تحديد الفترة الزمنية لنافذة الطلبات بدقيقة واحدة
                    limiterOptions.Window = TimeSpan.FromMinutes(1);

                    // تقسيم النافذة الزمنية إلى 6 أجزاء، مدة كل جزء 10 ثوانٍ
                    limiterOptions.SegmentsPerWindow = 6;

                    // تحديد الحد الأقصى للطلبات المسموح بانتظارها في قائمة الانتظار
                    limiterOptions.QueueLimit = 10;

                    // معالجة الطلبات المنتظرة حسب ترتيب وصولها، الأقدم أولاً
                    limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;

                    // تفعيل التجديد التلقائي للتصاريح المتاحة لاستقبال الطلبات
                    limiterOptions.AutoReplenishment = true;
                });

                // إرجاع رمز HTTP 429 عند تجاوز الحد المسموح به ورفض الطلب
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            // إرجاع مجموعة الخدمات لدعم استدعاء الدوال بشكل متسلسل
            return services;
        }

        // Register output caching services to improve application performance.
        public static IServiceCollection AddAppOutputCaching(this IServiceCollection services)
        {
            // تسجيل خدمة التخزين المؤقت لمخرجات الطلبات
            services.AddOutputCache(options =>
            {
                // تحديد الحد الأقصى لحجم التخزين المؤقت بمقدار 100 ميجابايت
                options.SizeLimit = 100 * 1024 * 1024; //10 Mb

                // إضافة سياسة تخزين مؤقت افتراضية لجميع نقاط النهاية
                options.AddBasePolicy(policy =>

                    // تحديد مدة الاحتفاظ بالبيانات المخزنة مؤقتاً بـ 60 ثانية
                    policy.Expire(TimeSpan.FromSeconds(60))
                );
            });

            // إرجاع مجموعة الخدمات لدعم استدعاء الدوال بشكل متسلسل
            return services;
        }

        // Register OpenTelemetry services for application performance monitoring, distributed tracing, and metrics collection.
        public static IServiceCollection AddAppOpenTelememrty(this IServiceCollection services)
        {
            // تسجيل خدمات OpenTelemetry
            services.AddOpenTelemetry()

                // تحديد اسم الخدمة الذي سيظهر في بيانات المراقبة
                .ConfigureResource(res => res.AddService("overservice"))

                // إعداد تتبع العمليات والطلبات (Distributed Tracing)
                .WithTracing(tracing =>
                {
                    // جمع بيانات الطلبات الواردة إلى ASP.NET Core
                    // وجمع بيانات طلبات HTTP الصادرة من HttpClient
                    tracing.AddAspNetCoreInstrumentation()
                           .AddHttpClientInstrumentation();

                    // إرسال بيانات التتبع إلى نظام مراقبة يدعم بروتوكول OTLP
                    tracing.AddOtlpExporter();
                })

                // إعداد جمع القياسات والإحصائيات (Metrics)
                .WithMetrics(metrics =>
                {
                    // جمع قياسات طلبات ASP.NET Core
                    // وجمع قياسات طلبات HttpClient
                    metrics.AddAspNetCoreInstrumentation()
                           .AddHttpClientInstrumentation();

                    // إرسال القياسات إلى نظام مراقبة يدعم بروتوكول OTLP
                    metrics.AddOtlpExporter()

                           // توفير القياسات عبر نقطة النهاية /metrics
                           // لاستخدامها بواسطة Prometheus
                           .AddPrometheusExporter();
                });

            // إرجاع مجموعة الخدمات لدعم استدعاء الدوال بشكل متسلسل
            return services;

        }
        public static IServiceCollection AddSignalR(this IServiceCollection services)
        {

            return services;
        }

        public static IApplicationBuilder UseCoreMiddlewares(this IApplicationBuilder app, IConfiguration configuration)
        {
            // 1. Exception handling should be FIRST to catch all errors
            app.UseExceptionHandler();
            // 2. Status code pages for handling HTTP status codes
            app.UseStatusCodePages();

            // 3. HTTPS redirection (before any other middleware that might generate URLs)
            //وظيفته تحويل الطلبات القادمة باستخدام HTTP إلى HTTPS.
            app.UseHttpsRedirection();

            // 4. Serilog request logging (early to log all requests)
            // app.UseSerilogRequestLogging();

            // 5. CORS (before authentication/authorization)
            app.UseCors(configuration["AppSettings:CorsPolicyName"]!);

            // 6. Rate limiting (before authentication to protect auth endpoints)
            app.UseRateLimiter();

            // 7. Authentication (must come before authorization)
            app.UseAuthentication();

            // 8. Authorization (must come after authentication)
            app.UseAuthorization();

            // 9. Output caching (after auth to cache based on user context)
            app.UseOutputCache();
            return app;
        }

    }
}
