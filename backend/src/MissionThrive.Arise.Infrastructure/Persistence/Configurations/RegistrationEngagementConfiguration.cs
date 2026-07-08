using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MissionThrive.Arise.Domain.Entities;

namespace MissionThrive.Arise.Infrastructure.Persistence.Configurations;

public class RegistrationEngagementConfiguration : IEntityTypeConfiguration<RegistrationEngagement>
{
    public void Configure(EntityTypeBuilder<RegistrationEngagement> builder)
    {
        builder.ToTable("RegistrationEngagement");

        builder.HasKey(e => e.RegistrationEngagementId);

        builder.Property(e => e.RegistrationEngagementId)
            .UseIdentityColumn();

        builder.Property(e => e.EngagementType)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.EngagementOther)
            .HasMaxLength(200);

        builder.HasIndex(e => e.RegistrationId)
            .HasDatabaseName("IX_RegistrationEngagement_RegistrationId");
    }
}
