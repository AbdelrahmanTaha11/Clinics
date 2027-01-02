using Clinics.Branches.Application.Clinics.Interfaces;
using Clinics.Branches.Application.Doctors.Abstractions;
using Clinics.Branches.Application.Schedules.Abstractions;
using Clinics.Branches.Contracts;
using Clinics.Branches.Infrastructure.Persistence;
using Clinics.Branches.Infrastructure.Queries;
using Clinics.Branches.Infrastructure.Repositories;
using Clinics.Branches.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Clinics.Branches.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBranchesInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<BranchesDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", "branches")));

        services.AddScoped<IClinicRepository, ClinicRepository>();
        services.AddScoped<IClinicQueries, ClinicQueries>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IDoctorQueries, DoctorQueries>();
        services.AddScoped<IDoctorScheduleRepository, DoctorScheduleRepository>();
        services.AddScoped<IDoctorScheduleQueries, DoctorScheduleQueries>();
        services.AddScoped<IBranchesCatalog, BranchesCatalog>();

        return services;
    }
}