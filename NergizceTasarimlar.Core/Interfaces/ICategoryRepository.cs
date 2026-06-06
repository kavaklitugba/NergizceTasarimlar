using NergizceTasarimlar.Core.Entities;

namespace NergizceTasarimlar.Core.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<Category>> GetActiveCategoriesAsync();
    Task<Category?> GetBySlugAsync(string slug);
    Task<Category?> GetWithProductsAsync(int id);
}
