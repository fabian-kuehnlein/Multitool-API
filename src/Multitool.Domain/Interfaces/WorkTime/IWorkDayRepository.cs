using Multitool.Domain.Entities.WorkTime;

namespace Multitool.Domain.Interfaces.WorkTime;

public interface IWorkDayRepository
{
    Task<List<WorkDay>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<WorkDay?> GetByIdAsync(int id);
    Task<WorkDay?> GetWorkDayByDateAsync(DateTime date);
    Task<int> GetTotalOvertimeAsync();
    Task<int> CreateWorkDayAsync(WorkDay workDay);
    Task UpdateWorkDayAsync(WorkDay workDay);
    Task DeleteWorkDayAsync(WorkDay workDay);
}
