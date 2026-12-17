using MechanicShop.Api;
using MechanicShop.Application;
using MechanicShop.Infrastructure;
using MechanicShop.Infrastructure.Data;
using MechanicShop.Infrastructure.RealTime;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Register Razor Components with Interactive WebAssembly support
builder.Services.AddRazorComponents()
   // تسجيل دعم التفاعل باستخدام WebAssembly لتشغيل مكونات Blazor داخل المتصفح
   .AddInteractiveWebAssemblyComponents();

builder.Services
    .AddPresentation(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

// Configure Serilog as the application's logging provider
// and load its settings from appsettings.json.
builder.Host.UseSerilog((context, loggerConfig) =>
   loggerConfig.ReadFrom.Configuration(context.Configuration));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // تفعيل نقطة النهاية لعرض مستند OpenAPI بصيغة JSON
    app.MapOpenApi();
    // تفعيل واجهة Swagger UI لاستعراض واختبار واجهات API
    app.UseSwaggerUI(options =>
    {
        // تحديد رابط مستند OpenAPI واسم إصدار API المعروض
        options.SwaggerEndpoint("/openapi/v1.json", "MechanicShop Api V1");
        // تفعيل إمكانية الوصول إلى Endpoint معين عبر رابط مباشر
        options.EnableDeepLinking();
        // عرض الوقت المستغرق لتنفيذ كل طلب API
        options.DisplayRequestDuration();
        // تفعيل خاصية البحث والتصفية عن Endpoints
        options.EnableFilter();
    });

    await app.InitialiseDatabaseAsync();

    // in blazor
    // تفعيل أدوات تصحيح الأخطاء (Debugging) لتطبيق Blazor WebAssembly أثناء التطوير
    app.UseWebAssemblyDebugging();

}

else
{
    //// Enable HTTP Strict Transport Security (HSTS)
    // تفعيل خاصية HTTP Strict Transport Security (HSTS)
    // إجبار المتصفح على استخدام HTTPS بدلاً من HTTP لحماية الاتصال
    //http to https
    app.UseHsts();
}

app.UseCoreMiddlewares(builder.Configuration);
// Map controller endpoints to the request pipeline
// ربط مسارات وحدات التحكم (Controllers) لاستقبال طلبات HTTP
app.MapControllers();
// Enable antiforgery middleware to validate antiforgery tokens
// تفعيل الوسيط المسؤول عن التحقق من رموز الحماية من هجمات تزوير الطلبات
app.UseAntiforgery();
// Map static assets such as CSS, JavaScript, and images
// ربط الملفات الثابتة مثل ملفات التنسيق والبرمجة والصور
app.MapStaticAssets();

//app.MapRazorComponents<App>().AllowAnonymous()
//    .AddInteractiveServerRenderMode()
//    .AddAdditionalAssemblies(typeof(MechanicShop.Client._Imports).Assembly);


// Map the WorkOrderHub endpoint for real-time communication
// ربط نقطة اتصال WorkOrderHub لتمكين التواصل الفوري بين السيرفر والعملاء
app.MapHub<WorkOrderHub>("/hubs/workorders");

app.Run();
