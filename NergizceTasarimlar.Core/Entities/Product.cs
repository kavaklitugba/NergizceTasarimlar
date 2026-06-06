namespace NergizceTasarimlar.Core.Entities;

public class Product : BaseEntity
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public string? Materials { get; set; }        // Kullanılan malzemeler
    public string? HowToMake { get; set; }         // Yapılış anlatımı
    public decimal? Price { get; set; }
    public bool IsFeatured { get; set; } = false;
    public int ViewCount { get; set; } = 0;
    public string? Slug { get; set; }
    public string? Tags { get; set; }              // Virgülle ayrılmış etiketler

    // Navigation
    public Category? Category { get; set; }
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}
