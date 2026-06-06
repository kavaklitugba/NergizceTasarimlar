namespace NergizceTasarimlar.Core.Entities;

public class ProductImage : BaseEntity
{
    public int ProductId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsMain { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;

    // Navigation
    public Product? Product { get; set; }
}
