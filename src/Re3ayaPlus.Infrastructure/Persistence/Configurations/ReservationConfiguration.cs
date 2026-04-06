using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Re3ayaPlus.Domain.Entities;

namespace Re3ayaPlus.Infrastructure.Persistence.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Status).HasConversion<string>();
        builder.Property(r => r.Notes).HasMaxLength(500);

        builder.HasOne(r => r.Patient)
            .WithMany(p => p.Reservations)
            .HasForeignKey(r => r.PatientId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(r => r.Nurse)
            .WithMany(n => n.Reservations)
            .HasForeignKey(r => r.NurseId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}