using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scheduly.Domain.Entities;

namespace Scheduly.Infrastructure.Data.EntityConfigurations;

public sealed class BlockedDateConfiguration : IEntityTypeConfiguration<BlockedDate>
{
    public void Configure(EntityTypeBuilder<BlockedDate> builder)
    {
        builder.ToTable("BlockedDates");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        builder.Property(b => b.Date).IsRequired();
        builder.Property(b => b.Reason).IsRequired().HasMaxLength(500);

        builder.HasOne<Professional>()
            .WithMany()
            .HasForeignKey(b => b.ProfessionalId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
