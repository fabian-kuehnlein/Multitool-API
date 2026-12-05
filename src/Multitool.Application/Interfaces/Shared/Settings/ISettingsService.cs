using Multitool.Application.Models.Shared;

namespace Multitool.Application.Interfaces.Shared;

public interface ISettingsService
{
    Task<SettingsModel> GetSettingsAsync();
    Task UpdateSettingAsync(string module, string key, UpdateSettingRequest request);
}
