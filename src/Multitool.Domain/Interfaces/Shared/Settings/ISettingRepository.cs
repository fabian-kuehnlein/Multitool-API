using Multitool.Domain.Entities.Shared;

namespace Multitool.Domain.Interfaces.Shared;

public interface ISettingRepository
{
    Task<List<Setting>> GetSettingsAsync();
    Task<Setting?> GetSettingByKeyAsync(string key);
    Task CreateSettingAsync(Setting setting);
    Task UpdateSettingAsync(Setting setting);
}
