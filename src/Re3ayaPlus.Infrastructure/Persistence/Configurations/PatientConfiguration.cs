using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Re3ayaPlus.Domain.Entities;

namespace Re3ayaPlus.Infrastructure.Persistence.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.LastName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Email).HasMaxLength(100).IsRequired();
        builder.Property(p => p.PhoneNumber).HasMaxLength(20);
        builder.Property(p => p.Gender).HasMaxLength(10);

        builder.HasOne(p => p.MedicalHistory)
            .WithOne(m => m.Patient)
            .HasForeignKey<MedicalHistory>(m => m.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Address)
            .WithOne(a => a.Patient)
            .HasForeignKey<PatientAddress>(a => a.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}