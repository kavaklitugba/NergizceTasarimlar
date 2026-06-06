using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;
using NergizceTasarimlar.Core.Entities;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Web.Areas.Admin.Controllers;

public class SettingsController : AdminBaseController
{
    private readonly IAboutPageRepository _aboutRepo;
    private readonly IWebHostEnvironment _env;

    public SettingsController(ISiteSettingService s, IContactService c,
        IAboutPageRepository aboutRepo, IWebHostEnvironment env) : base(s, c)
    { _aboutRepo = aboutRepo; _env = env; }

    public async Task<IActionResult> Index() => View(await _settingService.GetAllSettingsAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSettings(Dictionary<string, string> settings)
    {
        foreach (var kv in settings) await _settingService.SetAsync(kv.Key, kv.Value ?? "");
        TempData["Success"] = "Ayarlar kaydedildi!";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> About()
    {
        var about = await _aboutRepo.GetAsync() ?? new AboutPage { Title = "Hakkımda", Content = "" };
        return View(about);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> About(AboutPage about, IFormFile? profileImage)
    {
        if (profileImage != null && profileImage.Length > 0)
        {
            var dir = Path.Combine(_env.WebRootPath, "images", "site");
            Directory.CreateDirectory(dir);
            var fn = $"profile_{Guid.NewGuid()}{Path.GetExtension(profileImage.FileName)}";
            var fp = Path.Combine(dir, fn);
            await using var stream = new FileStream(fp, FileMode.Create);
            await profileImage.CopyToAsync(stream);
            about.ProfileImagePath = $"/images/site/{fn}";
        }
        await _aboutRepo.SaveAsync(about);
        TempData["Success"] = "Hakkımda sayfası güncellendi!";
        return RedirectToAction("About");
    }
}
