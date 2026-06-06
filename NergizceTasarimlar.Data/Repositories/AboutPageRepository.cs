using Microsoft.EntityFrameworkCore;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Data.Repositories;

public class AboutPageRepository : IAboutPageRepository
{
    private readonly AppDbContext _context;
    public AboutPageRepository(AppDbContext context) { _context = context; }

    public async Task<AboutPage?> GetAsync()
        => await _context.AboutPages.FirstOrDefaultAsync();

    public async Task SaveAsync(AboutPage about)
    {
        var existing = await _context.AboutPages.FirstOrDefaultAsync();
        if (existing == null) { _context.AboutPages.Add(about); }
        else
        {
            existing.Title = about.Title;
            existing.Content = about.Content;
            existing.ProfileImagePath = about.ProfileImagePath;
            existing.VideoUrl = about.VideoUrl;
            existing.UpdatedAt = DateTime.Now;
        }
        await _context.SaveChangesAsync();
    }
}
