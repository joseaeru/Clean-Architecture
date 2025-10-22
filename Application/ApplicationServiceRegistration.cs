using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Aquí puedes registrar cosas propias de la capa Application:
            // Ejemplo: MediatR, AutoMapper, validadores FluentValidation, etc.

            // Ejemplo si usas AutoMapper:
            // services.AddAutoMapper(typeof(ApplicationServiceRegistration).Assembly);

            // Ejemplo si usas MediatR:
            // services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationServiceRegistration).Assembly));

            return services;
        }
    }
}
