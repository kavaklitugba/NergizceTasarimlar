using Microsoft.EntityFrameworkCore;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Data.Repositories;

public class ContactMessageRepository : Repository<ContactMessage>, IContactMessageRepository
{
    public ContactMessageRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<ContactMessage>> GetUnreadAsync()
        => await _dbSet.Where(m => !m.IsRead).OrderByDescending(m => m.CreatedAt).ToListAsync();

    public async Task<int> GetUnreadCountAsync()
        => await _dbSet.CountAsync(m => !m.IsRead);

    public async Task MarkAsReadAsync(int id)
    {
        var msg = await _dbSet.FindAsync(id);
        if (msg != null) { msg.IsRead = true; msg.ReadAt = DateTime.Now; await _context.SaveChangesAsync(); }
    }
}
