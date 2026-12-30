using Clinics.Branches.Application.Clinics;
using Microsoft.Extensions.DependencyInjection;

namespace Clinics.Branches.Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddBranchesPresentation(this IServiceCollection services)
    {
        services.AddScoped<CreateClinicHandler>();
        return services;
    }
}