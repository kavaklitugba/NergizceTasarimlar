using NergizceTasarimlar.Business.DTOs;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Business.Services;

public interface IContactService
{
    Task<IEnumerable<ContactMessageDto>> GetAllAsync();
    Task<IEnumerable<ContactMessageDto>> GetUnreadAsync();
    Task<ContactMessageDto?> GetByIdAsync(int id);
    Task<int> GetUnreadCountAsync();
    Task SendMessageAsync(ContactMessage message);
    Task MarkAsReadAsync(int id);
    Task DeleteAsync(int id);
}

public class ContactService : IContactService
{
    private readonly IContactMessageRepository _repo;
    public ContactService(IContactMessageRepository repo) { _repo = repo; }

    public async Task<IEnumerable<ContactMessageDto>> GetAllAsync()
    {
        var msgs = await _repo.GetAllAsync();
        return msgs.OrderByDescending(m => m.CreatedAt).Select(MapToDto);
    }

    public async Task<IEnumerable<ContactMessageDto>> GetUnreadAsync()
    {
        var msgs = await _repo.GetUnreadAsync();
        return msgs.Select(MapToDto);
    }

    public async Task<ContactMessageDto?> GetByIdAsync(int id)
    {
        var msg = await _repo.GetByIdAsync(id);
        return msg == null ? null : MapToDto(msg);
    }

    public async Task<int> GetUnreadCountAsync() => await _repo.GetUnreadCountAsync();

    public async Task SendMessageAsync(ContactMessage message)
    {
        message.CreatedAt = DateTime.Now;
        await _repo.AddAsync(message);
    }

    public async Task MarkAsReadAsync(int id) => await _repo.MarkAsReadAsync(id);

    public async Task DeleteAsync(int id)
    {
        var msg = await _repo.GetByIdAsync(id);
        if (msg != null) await _repo.DeleteAsync(msg);
    }

    private static ContactMessageDto MapToDto(ContactMessage m) => new()
    {
        Id = m.Id, Name = m.Name, Email = m.Email, Phone = m.Phone,
        Subject = m.Subject, Message = m.Message, IsRead = m.IsRead,
        CreatedAt = m.CreatedAt, ReadAt = m.ReadAt
    };
}
