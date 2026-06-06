using NergizceTasarimlar.Core.Entities;

namespace NergizceTasarimlar.Core.Interfaces;

public interface IAboutPageRepository
{
    Task<AboutPage?> GetAsync();
    Task SaveAsync(AboutPage about);
}
