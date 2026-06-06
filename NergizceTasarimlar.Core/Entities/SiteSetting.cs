namespace NergizceTasarimlar.Core.Entities;

public class SiteSetting
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string? Description { get; set; }
    public string? GroupName { get; set; }
}
