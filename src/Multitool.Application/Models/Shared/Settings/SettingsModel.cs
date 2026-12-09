namespace Multitool.Application.Models.Shared;

/// <summary>
/// Complete settings object returned by GET /api/Settings, grouped by module.
/// </summary>
public record SettingsModel(
    WorktimeSettingsModel Worktime);
