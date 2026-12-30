using Clinics.Branches.Application.Clinics.Commands;
using Clinics.Branches.Application.Clinics.Queries;
using Clinics.Branches.Application.Doctors.Commands;
using Clinics.Branches.Application.Doctors.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Clinics.Branches.Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddBranchesPresentation(this IServiceCollection services)
    {
        services.AddScoped<CreateClinicHandler>();
        services.AddScoped<CreateClinicHandler>();
        services.AddScoped<GetClinicsHandler>();
        services.AddScoped<GetClinicByIdHandler>();
        services.AddScoped<CreateDoctorHandler>();
        services.AddScoped<GetDoctorsByClinicHandler>();
        return services;
    }
}