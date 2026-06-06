namespace NergizceTasarimlar.Core.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImagePath { get; set; }
    public string? Slug { get; set; }
    public int DisplayOrder { get; set; } = 0;
    public string? ColorHex { get; set; } // Kategori rengi (UI için)

    // Navigation
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
