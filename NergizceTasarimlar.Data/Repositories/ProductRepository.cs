using Microsoft.EntityFrameworkCore;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Data.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Product>> GetActiveProductsAsync()
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images.Where(i => i.IsMain))
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Product>> GetFeaturedProductsAsync()
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images.Where(i => i.IsMain))
            .Where(p => p.IsActive && p.IsFeatured)
            .OrderByDescending(p => p.CreatedAt)
            .Take(8)
            .ToListAsync();

    public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images.Where(i => i.IsMain))
            .Where(p => p.IsActive && p.CategoryId == categoryId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task<Product?> GetWithImagesAsync(int id)
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Product?> GetBySlugAsync(string slug)
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
            .FirstOrDefaultAsync(p => p.Slug == slug);

    public async Task<IEnumerable<Product>> SearchAsync(string query)
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images.Where(i => i.IsMain))
            .Where(p => p.IsActive && (
                p.Name.Contains(query) ||
                (p.ShortDescription != null && p.ShortDescription.Contains(query)) ||
                (p.Tags != null && p.Tags.Contains(query))))
            .ToListAsync();

    public async Task<IEnumerable<Product>> GetAllWithDetailsAsync()
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task IncrementViewCountAsync(int id)
    {
        var product = await _dbSet.FindAsync(id);
        if (product != null)
        {
            product.ViewCount++;
            await _context.SaveChangesAsync();
        }
    }
}
