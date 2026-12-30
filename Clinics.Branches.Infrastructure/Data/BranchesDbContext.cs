using Clinics.Branches.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinics.Branches.Infrastructure.Persistence;

public class BranchesDbContext(DbContextOptions<BranchesDbContext> options) : DbContext(options)
{
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("branches");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BranchesDbContext).Assembly);
    }
}