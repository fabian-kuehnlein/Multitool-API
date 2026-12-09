using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Entities.WorkTime;
using Multitool.Domain.Interfaces.WorkTime;
using Multitool.Infrastructure.Data;

namespace Multitool.Infrastructure.Repositories.WorkTime;

public class WorkDayRepository(AppDbContext db) : IWorkDayRepository
{
    public async Task<List<WorkDay>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await db.WorkDays
            .AsNoTracking()
            .Where(w => w.Date >= startDate && w.Date < endDate)
            .OrderBy(w => w.Date)
            .ToListAsync();
    }

    public async Task<WorkDay?> GetByIdAsync(int id)
    {
        return await db.WorkDays.FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<WorkDay?> GetWorkDayByDateAsync(DateTime date)
    {
        return await db.WorkDays.FirstOrDefaultAsync(w => w.Date == date);
    }

    public async Task<int> GetTotalOvertimeAsync()
    {
        return await db.WorkDays.SumAsync(w => w.OvertimeMinutes);
    }

    public async Task<int> CreateWorkDayAsync(WorkDay workDay)
    {
        await db.WorkDays.AddAsync(workDay);
        await db.SaveChangesAsync();

        return workDay.Id;
    }

    public async Task UpdateWorkDayAsync(WorkDay workDay)
    {
        db.WorkDays.Update(workDay);
        await db.SaveChangesAsync();
    }

    public async Task DeleteWorkDayAsync(WorkDay workDay)
    {
        db.WorkDays.Remove(workDay);
        await db.SaveChangesAsync();
    }
}
