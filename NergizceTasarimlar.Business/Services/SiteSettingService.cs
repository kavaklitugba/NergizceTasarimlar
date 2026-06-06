using Microsoft.Extensions.Caching.Memory;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Business.Services;

public interface ISiteSettingService
{
    Task<string?> GetAsync(string key);
    Task<string> GetAsync(string key, string defaultValue);
    Task SetAsync(string key, string value);
    Task<Dictionary<string, string>> GetAllAsync();
    Task<IEnumerable<SiteSetting>> GetAllSettingsAsync();
    void InvalidateCache();
}

public class SiteSettingService : ISiteSettingService
{
    private readonly ISiteSettingRepository _repo;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "site_settings";

    public SiteSettingService(ISiteSettingRepository repo, IMemoryCache cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task<string?> GetAsync(string key)
    {
        var dict = await GetAllAsync();
        return dict.TryGetValue(key, out var val) ? val : null;
    }

    public async Task<string> GetAsync(string key, string defaultValue)
        => (await GetAsync(key)) ?? defaultValue;

    public async Task SetAsync(string key, string value)
    {
        await _repo.SetValueAsync(key, value);
        InvalidateCache();
    }

    public async Task<Dictionary<string, string>> GetAllAsync()
    {
        if (!_cache.TryGetValue(CacheKey, out Dictionary<string, string>? result))
        {
            result = await _repo.GetAsDictionaryAsync();
            _cache.Set(CacheKey, result, TimeSpan.FromHours(1));
        }
        return result!;
    }

    public async Task<IEnumerable<SiteSetting>> GetAllSettingsAsync()
        => await _repo.GetAllAsync();

    public void InvalidateCache() => _cache.Remove(CacheKey);
}
