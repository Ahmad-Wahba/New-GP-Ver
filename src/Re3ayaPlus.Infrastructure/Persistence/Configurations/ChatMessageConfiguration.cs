using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Re3ayaPlus.Domain.Entities;

namespace Re3ayaPlus.Infrastructure.Persistence.Configurations;

public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.MediaType).HasConversion<string>();

        // بنعرف الـ FK يدوياً هنا عشان مفيش navigation في ApplicationUser
        builder.HasIndex(c => new { c.SenderId, c.ReceiverId });

        builder.Property(c => c.SenderId).IsRequired();
        builder.Property(c => c.ReceiverId).IsRequired();
    }
}