using Microsoft.Extensions.Caching.Memory;
using NergizceTasarimlar.Business.DTOs;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Business.Services;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
    Task<IEnumerable<CategoryDto>> GetActiveAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto?> GetBySlugAsync(string slug);
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
    void InvalidateCache();
}

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "categories_all";
    private const string ActiveCacheKey = "categories_active";

    public CategoryService(ICategoryRepository repo, IMemoryCache cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        if (!_cache.TryGetValue(CacheKey, out IEnumerable<CategoryDto>? result))
        {
            var cats = await _repo.GetAllAsync();
            result = cats.Select(MapToDto).ToList();
            _cache.Set(CacheKey, result, TimeSpan.FromMinutes(30));
        }
        return result!;
    }

    public async Task<IEnumerable<CategoryDto>> GetActiveAsync()
    {
        if (!_cache.TryGetValue(ActiveCacheKey, out IEnumerable<CategoryDto>? result))
        {
            var cats = await _repo.GetActiveCategoriesAsync();
            result = cats.Select(MapToDto).ToList();
            _cache.Set(ActiveCacheKey, result, TimeSpan.FromMinutes(30));
        }
        return result!;
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var cat = await _repo.GetByIdAsync(id);
        return cat == null ? null : MapToDto(cat);
    }

    public async Task<CategoryDto?> GetBySlugAsync(string slug)
    {
        var cat = await _repo.GetBySlugAsync(slug);
        return cat == null ? null : MapToDto(cat);
    }

    public async Task CreateAsync(Category category)
    {
        category.Slug = GenerateSlug(category.Name);
        await _repo.AddAsync(category);
        InvalidateCache();
    }

    public async Task UpdateAsync(Category category)
    {
        category.UpdatedAt = DateTime.Now;
        if (string.IsNullOrEmpty(category.Slug))
            category.Slug = GenerateSlug(category.Name);
        await _repo.UpdateAsync(category);
        InvalidateCache();
    }

    public async Task DeleteAsync(int id)
    {
        var cat = await _repo.GetByIdAsync(id);
        if (cat != null) { await _repo.DeleteAsync(cat); InvalidateCache(); }
    }

    public void InvalidateCache()
    {
        _cache.Remove(CacheKey);
        _cache.Remove(ActiveCacheKey);
    }

    private static CategoryDto MapToDto(Category c) => new()
    {
        Id = c.Id, Name = c.Name, Description = c.Description,
        ImagePath = c.ImagePath, Slug = c.Slug, ColorHex = c.ColorHex,
        DisplayOrder = c.DisplayOrder, IsActive = c.IsActive,
        ProductCount = c.Products?.Count(p => p.IsActive) ?? 0
    };

    private static string GenerateSlug(string name)
    {
        var slug = name.ToLowerInvariant()
            .Replace("ş", "s").Replace("ı", "i").Replace("ğ", "g")
            .Replace("ü", "u").Replace("ö", "o").Replace("ç", "c")
            .Replace(" ", "-").Replace("--", "-");
        return slug.Trim('-');
    }
}
