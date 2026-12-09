using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Multitool.Domain.Entities.Calendar;
using Multitool.Domain.Entities.Shared;

namespace Multitool.Infrastructure.Data.Configurations.Calendar;

public sealed class EventConfiguration : IEntityTypeConfiguration<CalendarEvent>
{
    public void Configure(EntityTypeBuilder<CalendarEvent> builder)
    {
        builder.ToTable("events", "calendar");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).ValueGeneratedOnAdd();
        builder.Property(e => e.UserId).IsRequired();
        builder.Property(e => e.Title).IsRequired();
        builder.Property(e => e.Note);
        builder.Property(e => e.StartDateTime).IsRequired();
        builder.Property(e => e.EndDateTime);
        builder.Property(e => e.IsAllDay).IsRequired();
        builder.Property(e => e.CategoryId).IsRequired();
        builder.Property(e => e.RecurrenceRule);
        builder.Property(e => e.RecurrenceEnd);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(e => e.CategoryId)
            .HasConstraintName("fk_calendar_events_category_id");
    }
}
