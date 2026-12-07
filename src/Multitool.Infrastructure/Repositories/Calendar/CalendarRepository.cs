using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Interfaces.Calendar;
using Multitool.Infrastructure.Data;
using Multitool.Domain.Entities.Calendar;

namespace Multitool.Infrastructure.Repositories.Calendar;

public class CalendarRepository(AppDbContext db) : ICalendarRepository
{
    public async Task<CalendarEvent?> GetByIdAsync(int id)
        => await db.CalendarEvents.FirstOrDefaultAsync(e => e.Id == id);

    public async Task<List<CalendarEvent>> GetEventsByRangeAsync(DateTime start, DateTime end, string? categories)
    {
        List<int>? categoryIds = null;
        if (!string.IsNullOrWhiteSpace(categories))
        {
            categoryIds = categories
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(int.Parse)
                .ToList();
        }
        
        var query = db.CalendarEvents
            .Where(e =>
                (e.StartDateTime < end && (e.EndDateTime == null || e.EndDateTime > start))
                ||
                (e.RecurrenceRule != null && (e.RecurrenceEnd == null || e.RecurrenceEnd >= start))
            );

        if (categoryIds is { Count: > 0 })
        {
            query = query.Where(e => categoryIds.Contains(e.CategoryId));
        }

        return await query.ToListAsync();
    }

    public async Task<List<CalendarEvent>> SearchCalendarEventsAsync(string searchString)
    {
        var pattern = searchString.Trim().ToLower();

        var results = await db.CalendarEvents
            .AsNoTracking()
            .Where(e =>
                e.Title.ToLower().Contains(pattern)
                ||
                (
                    e.Note != null && e.Note.ToLower().Contains(pattern)))
            .OrderBy(e => e.StartDateTime)
            .ToListAsync();

        return results;
    }

    public async Task<long> CreateEventAsync(CalendarEvent entity)
    {
        db.CalendarEvents.Add(entity);
        await db.SaveChangesAsync();

        return entity.Id;
    }

    public async Task UpdateEventAsync(CalendarEvent entity)
    {
        db.CalendarEvents.Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteEventAsync(CalendarEvent entity)
    {
        db.CalendarEvents.Remove(entity);
        await db.SaveChangesAsync();
    }

    // Maintenance query of the cleanup cron job: intentionally spans all users.
    public Task<List<CalendarEvent>> GetEventsOlderThanAsync(DateTime date)
    {
        return db.CalendarEvents
            .IgnoreQueryFilters()
            .Where(e =>
                // Non-recurring events that ended before the threshold
                (string.IsNullOrWhiteSpace(e.RecurrenceRule) &&
                    ((e.EndDateTime ?? e.StartDateTime) < date))
                ||
                // Recurring events with a recurrence that end before the threshold
                (!string.IsNullOrWhiteSpace(e.RecurrenceRule) &&
                    e.RecurrenceEnd != null &&
                    e.RecurrenceEnd < date)
            )
            .ToListAsync();
    }
}
