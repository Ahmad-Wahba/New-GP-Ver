using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Re3ayaPlus.Domain.Entities;

namespace Re3ayaPlus.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Comment).HasMaxLength(500);

        builder.HasOne(r => r.Reservation)
            .WithOne(r => r.Review)
            .HasForeignKey<Review>(r => r.ReservationId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(r => r.Patient)
            .WithMany()
            .HasForeignKey(r => r.PatientId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(r => r.Nurse)
            .WithMany(n => n.Reviews)
            .HasForeignKey(r => r.NurseId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}