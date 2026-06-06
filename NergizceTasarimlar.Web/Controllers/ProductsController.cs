using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;

namespace NergizceTasarimlar.Web.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly ISiteSettingService _settingService;

    public ProductsController(IProductService productService, ICategoryService categoryService, ISiteSettingService settingService)
    {
        _productService = productService;
        _categoryService = categoryService;
        _settingService = settingService;
    }

    public async Task<IActionResult> Index(int? categoryId, string? search)
    {
        ViewBag.Categories = await _categoryService.GetActiveAsync();
        ViewBag.Settings = await _settingService.GetAllAsync();
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.SearchQuery = search;

        if (!string.IsNullOrWhiteSpace(search))
        {
            ViewBag.Products = await _productService.SearchAsync(search);
        }
        else if (categoryId.HasValue)
        {
            ViewBag.Products = await _productService.GetByCategoryAsync(categoryId.Value);
            var selectedCat = await _categoryService.GetByIdAsync(categoryId.Value);
            ViewBag.SelectedCategory = selectedCat;
        }
        else
        {
            ViewBag.Products = await _productService.GetActiveAsync();
        }

        return View();
    }

    public async Task<IActionResult> Detail(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound();

        await _productService.IncrementViewAsync(id);

        ViewBag.Categories = await _categoryService.GetActiveAsync();
        ViewBag.Settings = await _settingService.GetAllAsync();

        // İlgili ürünler (aynı kategoriden)
        var related = (await _productService.GetByCategoryAsync(product.CategoryId))
            .Where(p => p.Id != id).Take(4);
        ViewBag.RelatedProducts = related;

        return View(product);
    }
}
