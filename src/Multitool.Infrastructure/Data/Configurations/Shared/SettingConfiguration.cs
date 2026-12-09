using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Identity;
using Multitool.Domain.Entities.Shared;

namespace Multitool.Infrastructure.Data.Configurations.Shared;

public sealed class SettingConfiguration : IEntityTypeConfiguration<Setting>
{
    public void Configure(EntityTypeBuilder<Setting> builder)
    {
        builder.ToTable("settings", "shared");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).ValueGeneratedOnAdd();
        builder.Property(s => s.UserId).IsRequired();
        builder.Property(s => s.Key).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Value).HasMaxLength(500).IsRequired();
        builder.Property(s => s.UpdatedAt).IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .HasConstraintName("fk_settings_user_id");

        // A user can only store one value per setting key.
        builder.HasIndex(s => new { s.UserId, s.Key }).IsUnique().HasDatabaseName("ux_settings_user_key");
    }
}
