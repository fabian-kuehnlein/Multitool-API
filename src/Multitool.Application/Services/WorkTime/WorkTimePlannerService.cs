using Mapster;
using Multitool.Application.Interfaces.Shared;
using Multitool.Application.Interfaces.WorkTime;
using Multitool.Application.Models.WorkTime;
using Multitool.Domain.Entities.WorkTime;
using Multitool.Domain.Enums;
using Multitool.Domain.Exceptions;
using Multitool.Domain.Interfaces.WorkTime;

namespace Multitool.Application.Services.WorkTime;

public class WorkTimePlannerService(
    IWorkDayRepository workDayRepository,
    ISettingsService settingsService) : IWorkTimePlannerService
{
    public async Task<List<WorkDayModel>> GetWorkDaysAsync(DateTime startDate, DateTime endDate)
    {
        var workDays = await workDayRepository.GetByDateRangeAsync(startDate, endDate);
        return workDays.Adapt<List<WorkDayModel>>();
    }

    public async Task<int> UpsertWorkDayAsync(UpsertWorkDayRequest request)
    {
        var existing = await workDayRepository.GetWorkDayByDateAsync(request.Date);

        if (existing is not null && existing.IsLocked)
            throw new InvalidOperationException($"WorkDay for {request.Date:yyyy-MM-dd} is locked. Unlock it before making changes.");

        if (existing is null)
        {
            var workDay = request.Adapt<WorkDay>();
            await CalculateWorkDayAsync(workDay);

            return await workDayRepository.CreateWorkDayAsync(workDay);
        }

        existing.StartTime = request.StartTime;
        existing.EndTime = request.EndTime;
        existing.BreakMinutes = request.BreakMinutes;
        existing.IsHomeOffice = request.IsHomeOffice;
        existing.Status = request.Status;

        await CalculateWorkDayAsync(existing);
        await workDayRepository.UpdateWorkDayAsync(existing);

        return existing.Id;
    }

    public async Task SetWorkDayLockedAsync(int id, bool isLocked)
    {
        var existing = await workDayRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"WorkDay with ID {id} not found.");

        existing.IsLocked = isLocked;
        
        await workDayRepository.UpdateWorkDayAsync(existing);
    }

    public async Task DeleteWorkDayAsync(int id)
    {
        var existing = await workDayRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"WorkDay with ID {id} not found.");

        if (existing.IsLocked)
            throw new InvalidOperationException($"WorkDay with ID {id} is locked. Unlock it before deleting.");

        await workDayRepository.DeleteWorkDayAsync(existing);
    }

    public async Task<int> GetTotalOvertimeAsync()
    {
        return await workDayRepository.GetTotalOvertimeAsync();
    }

    public async Task<int> GetHomeOfficeDaysCountAsync(int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1);

        var workDays = await workDayRepository.GetByDateRangeAsync(startDate, endDate);

        return workDays.Count(w => w.IsHomeOffice);
    }

    private async Task CalculateWorkDayAsync(WorkDay workDay)
    {
        if (workDay.Status == DayStatus.Holiday || workDay.Status == DayStatus.Vacation || workDay.Status == DayStatus.Sick)
        {
            workDay.WorkMinutes = 0;
            workDay.OvertimeMinutes = 0;
            return;
        }

        if (workDay.StartTime is null || workDay.EndTime is null)
        {
            workDay.WorkMinutes = 0;
            workDay.OvertimeMinutes = 0;
            return;
        }

        var dailyTargetMinutes = (await settingsService.GetSettingsAsync()).Worktime.DailyTargetMinutes;

        var totalMinutes = (int)(workDay.EndTime.Value.ToTimeSpan() - workDay.StartTime.Value.ToTimeSpan()).TotalMinutes;
        workDay.WorkMinutes = Math.Max(0, totalMinutes - workDay.BreakMinutes);
        workDay.OvertimeMinutes = workDay.WorkMinutes - dailyTargetMinutes;
    }
}
