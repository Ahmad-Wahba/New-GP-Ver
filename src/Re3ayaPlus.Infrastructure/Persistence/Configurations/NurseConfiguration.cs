using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Re3ayaPlus.Domain.Entities;

namespace Re3ayaPlus.Infrastructure.Persistence.Configurations;

public class NurseConfiguration : IEntityTypeConfiguration<Nurse>
{
    public void Configure(EntityTypeBuilder<Nurse> builder)
    {
        builder.HasKey(n => n.Id);
        builder.Property(n => n.FirstName).HasMaxLength(50).IsRequired();
        builder.Property(n => n.LastName).HasMaxLength(50).IsRequired();
        builder.Property(n => n.Email).HasMaxLength(100).IsRequired();
        builder.Property(n => n.PhoneNumber).HasMaxLength(20);
        builder.Property(n => n.Specialty).HasMaxLength(100);

        builder.HasOne(n => n.Address)
            .WithOne(a => a.Nurse)
            .HasForeignKey<NurseAddress>(a => a.NurseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}