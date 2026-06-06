using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;

namespace NergizceTasarimlar.Web.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public DashboardController(ISiteSettingService settingService, IContactService contactService,
        ICategoryService categoryService, IProductService productService)
        : base(settingService, contactService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var allProducts   = await _productService.GetAllAsync();
        var allCategories = await _categoryService.GetAllAsync();
        var allMessages   = await _contactService.GetAllAsync();
        var unread        = await _contactService.GetUnreadAsync();

        ViewBag.TotalProducts    = allProducts.Count();
        ViewBag.TotalCategories  = allCategories.Count();
        ViewBag.UnreadCount      = unread.Count();
        ViewBag.TotalMessages    = allMessages.Count();
        ViewBag.RecentMessages   = allMessages.Take(5);
        ViewBag.FeaturedProducts = allProducts.Count(p => p.IsFeatured);
        ViewBag.ActiveProducts   = allProducts.Count(p => p.IsActive);
        return View();
    }
}
