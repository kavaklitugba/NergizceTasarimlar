using NergizceTasarimlar.Core.Entities;

namespace NergizceTasarimlar.Core.Interfaces;

public interface ISiteSettingRepository
{
    Task<string?> GetValueAsync(string key);
    Task SetValueAsync(string key, string value);
    Task<IEnumerable<SiteSetting>> GetAllAsync();
    Task<IEnumerable<SiteSetting>> GetByGroupAsync(string group);
    Task<Dictionary<string, string>> GetAsDictionaryAsync();
}
