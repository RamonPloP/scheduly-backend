using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scheduly.Domain.Entities;

namespace Scheduly.Infrastructure.Data.EntityConfigurations;

public sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Phone).HasMaxLength(50);
        builder.Property(c => c.Email).HasMaxLength(200);
        builder.Property(c => c.Notes).HasMaxLength(2000);
        builder.Property(c => c.IsArchived).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();

        builder.HasOne<Professional>()
            .WithMany()
            .HasForeignKey(c => c.ProfessionalId)
            .OnDelete(DeleteBehavior.Restrict);

        // Global query filter: exclude archived clients by default
        builder.HasQueryFilter(c => !c.IsArchived);
    }
}
