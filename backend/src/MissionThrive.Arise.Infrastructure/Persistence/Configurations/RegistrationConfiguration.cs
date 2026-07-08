using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MissionThrive.Arise.Domain.Entities;

namespace MissionThrive.Arise.Infrastructure.Persistence.Configurations;

public class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
{
    public void Configure(EntityTypeBuilder<Registration> builder)
    {
        builder.ToTable("Registration");

        builder.HasKey(r => r.RegistrationId);

        builder.Property(r => r.RegistrationId)
            .UseIdentityColumn();

        builder.Property(r => r.FullName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.MobileNumber)
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(r => r.WhatsAppNumber)
            .HasColumnType("varchar(20)");

        builder.Property(r => r.EmailAddress)
            .HasColumnType("varchar(250)")
            .IsRequired();

        builder.Property(r => r.Occupation)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.OccupationOther)
            .HasMaxLength(200);

        builder.Property(r => r.ReferralSource)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.ReferralSourceOther)
            .HasMaxLength(200);

        builder.Property(r => r.ReferralPerson)
            .HasMaxLength(200);

        builder.Property(r => r.ReferralPersonMobile)
            .HasColumnType("varchar(20)");

        builder.Property(r => r.ConsentGiven)
            .IsRequired();

        builder.Property(r => r.CreatedDate)
            .HasDefaultValueSql("GETUTCDATE()")
            .IsRequired();

        builder.HasIndex(r => r.MobileNumber)
            .IsUnique()
            .HasDatabaseName("UQ_Registration_MobileNumber");

        builder.HasIndex(r => r.EmailAddress)
            .IsUnique()
            .HasDatabaseName("UQ_Registration_EmailAddress");

        builder.HasMany(r => r.Engagements)
            .WithOne(e => e.Registration)
            .HasForeignKey(e => e.RegistrationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
