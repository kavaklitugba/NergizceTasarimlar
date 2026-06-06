using Microsoft.EntityFrameworkCore;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Data.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
        => await _dbSet.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync();

    public async Task<Category?> GetBySlugAsync(string slug)
        => await _dbSet.FirstOrDefaultAsync(c => c.Slug == slug);

    public async Task<Category?> GetWithProductsAsync(int id)
        => await _dbSet.Include(c => c.Products.Where(p => p.IsActive))
                       .ThenInclude(p => p.Images.Where(i => i.IsMain))
                       .FirstOrDefaultAsync(c => c.Id == id);
}
