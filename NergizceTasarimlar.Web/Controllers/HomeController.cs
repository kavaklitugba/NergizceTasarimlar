using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;

namespace NergizceTasarimlar.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;
    private readonly ISiteSettingService _settingService;

    public HomeController(ICategoryService categoryService, IProductService productService, ISiteSettingService settingService)
    {
        _categoryService = categoryService;
        _productService = productService;
        _settingService = settingService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await _categoryService.GetActiveAsync();
        ViewBag.FeaturedProducts = await _productService.GetFeaturedAsync();
        ViewBag.Settings = await _settingService.GetAllAsync();
        return View();
    }

    public IActionResult Error()
    {
        return View();
    }
}
