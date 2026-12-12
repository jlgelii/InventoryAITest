using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Api.Configurations.Services
{
    public static class CorsServiceExtensions
    {
        public static void AddCorsAll(this IServiceCollection services)
        {
            services.AddCors(c =>
            {
                c.AddPolicy("CorsPolicy", options => options.AllowAnyOrigin()
                                                             .AllowAnyMethod()
                                                             .AllowAnyHeader());
            });
        }
    }
}
