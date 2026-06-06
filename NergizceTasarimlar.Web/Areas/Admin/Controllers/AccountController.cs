using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using NergizceTasarimlar.Business.Services;

namespace NergizceTasarimlar.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class AccountController : Controller
{
    private readonly ISiteSettingService _settingService;
    public AccountController(ISiteSettingService settingService) { _settingService = settingService; }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        var adminUser = await _settingService.GetAsync("AdminUsername", "admin");
        var adminPass = await _settingService.GetAsync("AdminPassword", "Nergizce2024!");

        if (username == adminUser && password == adminPass)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, username),
                new(ClaimTypes.Role, "Admin")
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "AdminAuth"));
            await HttpContext.SignInAsync("AdminAuth", principal, new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            });
            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }
        ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
        return View();
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("AdminAuth");
        return RedirectToAction("Login");
    }
}
