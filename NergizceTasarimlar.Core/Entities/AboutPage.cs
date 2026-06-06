namespace NergizceTasarimlar.Core.Entities;

public class AboutPage
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ProfileImagePath { get; set; }
    public string? VideoUrl { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
