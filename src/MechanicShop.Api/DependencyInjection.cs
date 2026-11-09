using MechanicShop.Infrastructure.Settings;

namespace MechanicShop.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection service , IConfiguration config)
        {
            service.Configure<AppSettings>(config.GetSection("AppSettings"));

            return service;
        }
    }
}
