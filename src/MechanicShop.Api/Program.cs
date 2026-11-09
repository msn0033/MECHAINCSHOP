using MechanicShop.Infrastructure.RealTime;

var builder = WebApplication.CreateBuilder(args);

var e = builder.Services;
var app = builder.Build();

app.MapHub<WorkOrderHub>("/hubs/workorders");

app.MapGet("/", () => "Hello World!");

app.Run();
