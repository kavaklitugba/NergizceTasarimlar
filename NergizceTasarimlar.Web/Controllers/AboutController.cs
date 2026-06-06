using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;
using NergizceTasarimlar.Core.Interfaces;

namespace NergizceTasarimlar.Web.Controllers;

public class AboutController : Controller
{
    private readonly IAboutPageRepository _aboutRepo;
    private readonly ISiteSettingService _settingService;
    private readonly ICategoryService _categoryService;

    public AboutController(IAboutPageRepository aboutRepo, ISiteSettingService settingService, ICategoryService categoryService)
    {
        _aboutRepo = aboutRepo;
        _settingService = settingService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var about = await _aboutRepo.GetAsync();
        ViewBag.Settings = await _settingService.GetAllAsync();
        ViewBag.Categories = await _categoryService.GetActiveAsync();
        return View(about);
    }
}
