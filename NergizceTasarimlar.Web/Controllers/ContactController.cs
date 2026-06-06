using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;
using NergizceTasarimlar.Core.Entities;

namespace NergizceTasarimlar.Web.Controllers;

public class ContactController : Controller
{
    private readonly IContactService _contactService;
    private readonly ISiteSettingService _settingService;
    private readonly ICategoryService _categoryService;

    public ContactController(IContactService contactService, ISiteSettingService settingService, ICategoryService categoryService)
    {
        _contactService = contactService;
        _settingService = settingService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Settings = await _settingService.GetAllAsync();
        ViewBag.Categories = await _categoryService.GetActiveAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string name, string email, string? phone, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(message))
        {
            TempData["Error"] = "Lütfen zorunlu alanları doldurun.";
            return RedirectToAction("Index");
        }

        await _contactService.SendMessageAsync(new ContactMessage
        {
            Name = name, Email = email, Phone = phone,
            Subject = subject, Message = message
        });

        TempData["Success"] = "Mesajınız başarıyla gönderildi! En kısa sürede size dönüş yapacağım.";
        return RedirectToAction("Index");
    }
}
