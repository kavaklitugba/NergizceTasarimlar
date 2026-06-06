using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;

namespace NergizceTasarimlar.Web.Areas.Admin.Controllers;

public class MessagesController : AdminBaseController
{
    public MessagesController(ISiteSettingService s, IContactService c) : base(s, c) { }

    public async Task<IActionResult> Index() => View(await _contactService.GetAllAsync());

    public async Task<IActionResult> Detail(int id)
    {
        var msg = await _contactService.GetByIdAsync(id);
        if (msg == null) return NotFound();
        if (!msg.IsRead) await _contactService.MarkAsReadAsync(id);
        return View(msg);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _contactService.DeleteAsync(id);
        TempData["Success"] = "Mesaj silindi.";
        return RedirectToAction("Index");
    }
}
