using Multitool.Application.Models.WorkTime;
using Multitool.Domain.Entities.WorkTime;
using Multitool.Domain.Enums;

namespace Multitool.Tests.Shared;

public static class WorkTimePlannerTestData
{
    public static WorkDay DefaultWorkDay => new()
    {
        Id = 1,
        UserId = AuthTestData.DefaultUser.Id,
        Date = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
        StartTime = new TimeOnly(8, 0),
        EndTime = new TimeOnly(16, 30),
        BreakMinutes = 30,
        IsHomeOffice = false,
        Status = DayStatus.Normal,
        IsLocked = false
    };

    public static WorkDayModel DefaultWorkDayModel => new()
    {
        Id = 1,
        Date = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
        StartTime = new TimeOnly(8, 0),
        EndTime = new TimeOnly(16, 30),
        BreakMinutes = 30,
        WorkMinutes = 450,
        OvertimeMinutes = -30,
        IsHomeOffice = false,
        Status = DayStatus.Normal,
        IsLocked = false
    };

    public static UpsertWorkDayRequest DefaultUpsertWorkDayRequest => new(
        new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
        new TimeOnly(8, 0),
        new TimeOnly(16, 30),
        30,
        false,
        DayStatus.Normal
    );

    public static LockWorkDayRequest DefaultLockWorkDayRequest => new(true);
}
