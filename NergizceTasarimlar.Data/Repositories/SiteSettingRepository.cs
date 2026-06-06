using Microsoft.EntityFrameworkCore;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Data.Repositories;

public class SiteSettingRepository : ISiteSettingRepository
{
    private readonly AppDbContext _context;
    public SiteSettingRepository(AppDbContext context) { _context = context; }

    public async Task<string?> GetValueAsync(string key)
    {
        var setting = await _context.SiteSettings.FirstOrDefaultAsync(s => s.Key == key);
        return setting?.Value;
    }

    public async Task SetValueAsync(string key, string value)
    {
        var setting = await _context.SiteSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (setting != null) { setting.Value = value; }
        else { _context.SiteSettings.Add(new SiteSetting { Key = key, Value = value }); }
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<SiteSetting>> GetAllAsync()
        => await _context.SiteSettings.OrderBy(s => s.GroupName).ThenBy(s => s.Key).ToListAsync();

    public async Task<IEnumerable<SiteSetting>> GetByGroupAsync(string group)
        => await _context.SiteSettings.Where(s => s.GroupName == group).ToListAsync();

    public async Task<Dictionary<string, string>> GetAsDictionaryAsync()
    {
        var settings = await _context.SiteSettings.ToListAsync();
        return settings.Where(s => s.Value != null).ToDictionary(s => s.Key, s => s.Value!);
    }
}
