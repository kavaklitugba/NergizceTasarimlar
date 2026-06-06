using NergizceTasarimlar.Core.Entities;

namespace NergizceTasarimlar.Core.Interfaces;

public interface IContactMessageRepository : IRepository<ContactMessage>
{
    Task<IEnumerable<ContactMessage>> GetUnreadAsync();
    Task<int> GetUnreadCountAsync();
    Task MarkAsReadAsync(int id);
}
