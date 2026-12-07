using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.WorkTime;

namespace Multitool.Infrastructure.Data.Configurations.WorkTime;

public sealed class WorkDayConfiguration : IEntityTypeConfiguration<WorkDay>
{
    public void Configure(EntityTypeBuilder<WorkDay> builder)
    {
        builder.ToTable("work_days", "worktime");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).ValueGeneratedOnAdd();
        builder.Property(e => e.UserId).IsRequired();
        builder.Property(e => e.Date).IsRequired();
        builder.Property(e => e.StartTime);
        builder.Property(e => e.EndTime);
        builder.Property(e => e.BreakMinutes).IsRequired();
        builder.Property(e => e.WorkMinutes).IsRequired();
        builder.Property(e => e.OvertimeMinutes).IsRequired();
        builder.Property(e => e.IsHomeOffice).IsRequired();
        builder.Property(e => e.Status).HasConversion<string>().IsRequired();
        builder.Property(e => e.IsLocked).IsRequired();

        // A work day is uniquely identified by its date per user; prevents duplicate
        // entries (and therefore double-counted overtime) per user and day.
        builder.HasIndex(e => new { e.UserId, e.Date }).IsUnique().HasDatabaseName("ux_work_days_user_date");
    }
}
