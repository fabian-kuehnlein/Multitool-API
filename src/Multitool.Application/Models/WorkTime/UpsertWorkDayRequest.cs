using Multitool.Domain.Enums;

namespace Multitool.Application.Models.WorkTime;

public record UpsertWorkDayRequest(
    DateTime Date,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    int BreakMinutes,
    bool IsHomeOffice,
    DayStatus Status
);
