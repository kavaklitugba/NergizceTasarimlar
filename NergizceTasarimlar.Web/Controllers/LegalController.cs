using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;

namespace NergizceTasarimlar.Web.Controllers;

public class LegalController : Controller
{
    private readonly ISiteSettingService _settingService;
    private readonly ICategoryService _categoryService;

    public LegalController(ISiteSettingService settingService, ICategoryService categoryService)
    {
        _settingService = settingService;
        _categoryService = categoryService;
    }

    private async Task SetCommonViewBag()
    {
        ViewBag.Settings = await _settingService.GetAllAsync();
        ViewBag.Categories = await _categoryService.GetActiveAsync();
    }

    public async Task<IActionResult> Privacy() { await SetCommonViewBag(); return View(); }
    public async Task<IActionResult> Kvkk() { await SetCommonViewBag(); return View(); }
    public async Task<IActionResult> Terms() { await SetCommonViewBag(); return View(); }
    public async Task<IActionResult> CookiePolicy() { await SetCommonViewBag(); return View(); }
}
