using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;
using NergizceTasarimlar.Core.Entities;

namespace NergizceTasarimlar.Web.Areas.Admin.Controllers;

public class ProductsController : AdminBaseController
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IWebHostEnvironment _env;

    public ProductsController(ISiteSettingService s, IContactService c,
        IProductService productService, ICategoryService categoryService, IWebHostEnvironment env)
        : base(s, c) { _productService = productService; _categoryService = categoryService; _env = env; }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllAsync();
        return View(products);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = await _categoryService.GetAllAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product, List<IFormFile>? imageFiles)
    {
        ViewBag.Categories = await _categoryService.GetAllAsync();
        if (!ModelState.IsValid) return View(product);

        var productId = await _productService.CreateAsync(product);

        if (imageFiles != null)
        {
            bool first = true; int order = 0;
            foreach (var file in imageFiles.Where(f => f.Length > 0))
            {
                var path = await SaveImageAsync(file, "products");
                await _productService.AddImageAsync(new ProductImage { ProductId = productId, ImagePath = path, IsMain = first, DisplayOrder = order++, AltText = product.Name });
                first = false;
            }
        }
        TempData["Success"] = "Ürün başarıyla eklendi!";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound();
        ViewBag.Categories = await _categoryService.GetAllAsync();
        ViewBag.ProductImages = product.Images;
        return View(new Product { Id = product.Id, CategoryId = product.CategoryId, Name = product.Name, ShortDescription = product.ShortDescription, Description = product.Description, Materials = product.Materials, HowToMake = product.HowToMake, Price = product.Price, IsFeatured = product.IsFeatured, IsActive = product.IsActive, Tags = product.Tags, Slug = product.Slug });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Product product, List<IFormFile>? imageFiles)
    {
        ViewBag.Categories = await _categoryService.GetAllAsync();
        if (!ModelState.IsValid) return View(product);
        await _productService.UpdateAsync(product);

        if (imageFiles != null)
        {
            var existing = await _productService.GetByIdAsync(product.Id);
            int order = existing?.Images.Count ?? 0;
            bool hasMain = existing?.Images.Any(i => i.IsMain) ?? false;
            foreach (var file in imageFiles.Where(f => f.Length > 0))
            {
                var path = await SaveImageAsync(file, "products");
                await _productService.AddImageAsync(new ProductImage { ProductId = product.Id, ImagePath = path, IsMain = !hasMain, DisplayOrder = order++, AltText = product.Name });
                hasMain = true;
            }
        }
        TempData["Success"] = "Ürün güncellendi!";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteImage(int imageId, int productId)
    {
        var p = await _productService.GetByIdAsync(productId);
        if (p != null)
        {
            var img = p.Images.FirstOrDefault(i => i.Id == imageId);
            if (img != null)
            {
                var fp = Path.Combine(_env.WebRootPath, img.ImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(fp)) System.IO.File.Delete(fp);
                await _productService.DeleteImageAsync(imageId);
            }
        }
        TempData["Success"] = "Resim silindi.";
        return RedirectToAction("Edit", new { id = productId });
    }

    [HttpPost]
    public async Task<IActionResult> SetMainImage(int imageId, int productId)
    {
        await _productService.SetMainImageAsync(productId, imageId);
        TempData["Success"] = "Ana resim güncellendi.";
        return RedirectToAction("Edit", new { id = productId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _productService.DeleteAsync(id);
        TempData["Success"] = "Ürün silindi.";
        return RedirectToAction("Index");
    }

    private async Task<string> SaveImageAsync(IFormFile file, string folder)
    {
        var dir = Path.Combine(_env.WebRootPath, "images", folder);
        Directory.CreateDirectory(dir);
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" }.Contains(ext)) ext = ".jpg";
        var fileName = $"{Guid.NewGuid()}{ext}";
        var path = Path.Combine(dir, fileName);
        await using var stream = new FileStream(path, FileMode.Create);
        await file.CopyToAsync(stream);
        return $"/images/{folder}/{fileName}";
    }
}
