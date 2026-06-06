using Microsoft.Extensions.Caching.Memory;
using NergizceTasarimlar.Business.DTOs;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Business.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<IEnumerable<ProductDto>> GetActiveAsync();
    Task<IEnumerable<ProductDto>> GetFeaturedAsync();
    Task<IEnumerable<ProductDto>> GetByCategoryAsync(int categoryId);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto?> GetBySlugAsync(string slug);
    Task<IEnumerable<ProductDto>> SearchAsync(string query);
    Task<int> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task AddImageAsync(ProductImage image);
    Task DeleteImageAsync(int imageId);
    Task SetMainImageAsync(int productId, int imageId);
    Task IncrementViewAsync(int id);
    void InvalidateCache();
}

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly IRepository<ProductImage> _imgRepo;
    private readonly IMemoryCache _cache;
    private const string FeaturedKey = "products_featured";
    private const string ActiveKey = "products_active";

    public ProductService(IProductRepository repo, IRepository<ProductImage> imgRepo, IMemoryCache cache)
    {
        _repo = repo;
        _imgRepo = imgRepo;
        _cache = cache;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var allProducts = await _repo.GetAllWithDetailsAsync();
        return allProducts.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetActiveAsync()
    {
        if (!_cache.TryGetValue(ActiveKey, out IEnumerable<ProductDto>? result))
        {
            var products = await _repo.GetActiveProductsAsync();
            result = products.Select(MapToDto).ToList();
            _cache.Set(ActiveKey, result, TimeSpan.FromMinutes(15));
        }
        return result!;
    }

    public async Task<IEnumerable<ProductDto>> GetFeaturedAsync()
    {
        if (!_cache.TryGetValue(FeaturedKey, out IEnumerable<ProductDto>? result))
        {
            var products = await _repo.GetFeaturedProductsAsync();
            result = products.Select(MapToDto).ToList();
            _cache.Set(FeaturedKey, result, TimeSpan.FromMinutes(15));
        }
        return result!;
    }

    public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(int categoryId)
    {
        var cacheKey = $"products_cat_{categoryId}";
        if (!_cache.TryGetValue(cacheKey, out IEnumerable<ProductDto>? result))
        {
            var products = await _repo.GetByCategoryAsync(categoryId);
            result = products.Select(MapToDto).ToList();
            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(15));
        }
        return result!;
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var p = await _repo.GetWithImagesAsync(id);
        return p == null ? null : MapToDto(p);
    }

    public async Task<ProductDto?> GetBySlugAsync(string slug)
    {
        var p = await _repo.GetBySlugAsync(slug);
        return p == null ? null : MapToDto(p);
    }

    public async Task<IEnumerable<ProductDto>> SearchAsync(string query)
    {
        var products = await _repo.SearchAsync(query);
        return products.Select(MapToDto);
    }

    public async Task<int> CreateAsync(Product product)
    {
        product.Slug = GenerateSlug(product.Name);
        await _repo.AddAsync(product);
        InvalidateCache();
        return product.Id;
    }

    public async Task UpdateAsync(Product product)
    {
        product.UpdatedAt = DateTime.Now;
        if (string.IsNullOrEmpty(product.Slug))
            product.Slug = GenerateSlug(product.Name);
        await _repo.UpdateAsync(product);
        InvalidateCache();
    }

    public async Task DeleteAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p != null) { await _repo.DeleteAsync(p); InvalidateCache(); }
    }

    public async Task AddImageAsync(ProductImage image)
    {
        await _imgRepo.AddAsync(image);
        InvalidateCache();
    }

    public async Task DeleteImageAsync(int imageId)
    {
        var img = await _imgRepo.GetByIdAsync(imageId);
        if (img != null) { await _imgRepo.DeleteAsync(img); InvalidateCache(); }
    }

    public async Task SetMainImageAsync(int productId, int imageId)
    {
        var images = await _imgRepo.FindAsync(i => i.ProductId == productId);
        foreach (var img in images)
        {
            img.IsMain = img.Id == imageId;
            await _imgRepo.UpdateAsync(img);
        }
        InvalidateCache();
    }

    public async Task IncrementViewAsync(int id) => await _repo.IncrementViewCountAsync(id);

    public void InvalidateCache()
    {
        _cache.Remove(FeaturedKey);
        _cache.Remove(ActiveKey);
        // Remove category caches too - simple approach
        for (int i = 1; i <= 20; i++)
            _cache.Remove($"products_cat_{i}");
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        Id = p.Id, CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name ?? string.Empty,
        CategoryColor = p.Category?.ColorHex,
        Name = p.Name, ShortDescription = p.ShortDescription,
        Description = p.Description, Materials = p.Materials,
        HowToMake = p.HowToMake, Price = p.Price,
        IsFeatured = p.IsFeatured, IsActive = p.IsActive,
        ViewCount = p.ViewCount, Slug = p.Slug, Tags = p.Tags,
        CreatedAt = p.CreatedAt,
        MainImagePath = p.Images.FirstOrDefault(i => i.IsMain)?.ImagePath
                        ?? p.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.ImagePath,
        Images = p.Images.OrderBy(i => i.DisplayOrder).Select(i => new ProductImageDto
        {
            Id = i.Id, ImagePath = i.ImagePath, AltText = i.AltText,
            IsMain = i.IsMain, DisplayOrder = i.DisplayOrder
        }).ToList()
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
