using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;
using NergizceTasarimlar.Core.Entities;

namespace NergizceTasarimlar.Web.Areas.Admin.Controllers;

public class CategoriesController : AdminBaseController
{
    private readonly ICategoryService _categoryService;
    private readonly IWebHostEnvironment _env;

    public CategoriesController(ISiteSettingService s, IContactService c,
        ICategoryService categoryService, IWebHostEnvironment env) : base(s, c)
    { _categoryService = categoryService; _env = env; }

    public async Task<IActionResult> Index() => View(await _categoryService.GetAllAsync());

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View(category);
        if (imageFile != null && imageFile.Length > 0)
            category.ImagePath = await SaveImageAsync(imageFile, "categories");
        await _categoryService.CreateAsync(category);
        TempData["Success"] = "Kategori başarıyla eklendi!";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cat = await _categoryService.GetByIdAsync(id);
        if (cat == null) return NotFound();
        return View(new Category { Id = cat.Id, Name = cat.Name, Description = cat.Description, ImagePath = cat.ImagePath, ColorHex = cat.ColorHex, DisplayOrder = cat.DisplayOrder, IsActive = cat.IsActive, Slug = cat.Slug });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Category category, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View(category);
        if (imageFile != null && imageFile.Length > 0)
            category.ImagePath = await SaveImageAsync(imageFile, "categories");
        await _categoryService.UpdateAsync(category);
        TempData["Success"] = "Kategori güncellendi!";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);
        TempData["Success"] = "Kategori silindi.";
        return RedirectToAction("Index");
    }

    private async Task<string> SaveImageAsync(IFormFile file, string folder)
    {
        var dir = Path.Combine(_env.WebRootPath, "images", folder);
        Directory.CreateDirectory(dir);
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var path = Path.Combine(dir, fileName);
        await using var stream = new FileStream(path, FileMode.Create);
        await file.CopyToAsync(stream);
        return $"/images/{folder}/{fileName}";
    }
}
