using Inventory.Application.Configurations.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Api.Configurations.Services
{
    public static class ValidationServiceExtensions
    {
        public static void AddValidators(this IServiceCollection services)
        {
            services.Scan(scan => scan
              .FromAssemblyOf<IValidationHandler>()
                .AddClasses(classes => classes.AssignableTo<IValidationHandler>())
                  .AsImplementedInterfaces()
                  .WithTransientLifetime());
        }
    }
}
