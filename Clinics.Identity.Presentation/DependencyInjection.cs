using Clinics.Identity.Application.Auth.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace Clinics.Identity.Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityPresentation(this IServiceCollection services)
    {
        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<LoginHandler>();
        return services;
    }
}