using Clinics.Appointments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinics.Appointments.Infrastructure.Persistence.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.ClinicId).IsRequired();
        builder.Property(a => a.DoctorId).IsRequired();
        builder.Property(a => a.PatientId).IsRequired();
        builder.Property(a => a.AppointmentDate).IsRequired();
        builder.Property(a => a.QueueNumber).IsRequired();

        builder.Property(a => a.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(a => a.CreatedAtUtc).IsRequired();

        // حارس منع الحجز المزدوج على مستوى الداتابيز!
        builder.HasIndex(a => new { a.DoctorId, a.AppointmentDate, a.QueueNumber })
            .IsUnique()
            .HasFilter("[Status] <> 'Cancelled' AND [Status] <> 'NoShow'");

        builder.HasIndex(a => new { a.DoctorId, a.AppointmentDate });
    }
}