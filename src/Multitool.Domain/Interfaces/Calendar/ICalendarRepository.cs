using Multitool.Domain.Entities.Calendar;

namespace Multitool.Domain.Interfaces.Calendar;

public interface ICalendarRepository
{
    Task<CalendarEvent?> GetByIdAsync(int id);
    Task<List<CalendarEvent>> GetEventsByRangeAsync(DateTime start, DateTime end, string categories);
    Task<List<CalendarEvent>> SearchCalendarEventsAsync(string searchString);
    Task<long> CreateEventAsync(CalendarEvent createEvent);
    Task UpdateEventAsync(CalendarEvent updateEvent);
    Task DeleteEventAsync(CalendarEvent entity);
    Task<List<CalendarEvent>> GetEventsOlderThanAsync(DateTime date);
}