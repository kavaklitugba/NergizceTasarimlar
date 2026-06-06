using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NergizceTasarimlar.Business.Services;

namespace NergizceTasarimlar.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminAuth")]
public abstract class AdminBaseController : Controller
{
    protected readonly ISiteSettingService _settingService;
    protected readonly IContactService _contactService;

    protected AdminBaseController(ISiteSettingService settingService, IContactService contactService)
    {
        _settingService = settingService;
        _contactService = contactService;
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ViewBag.UnreadMessages = await _contactService.GetUnreadCountAsync();
        ViewBag.SiteTitle = await _settingService.GetAsync("SiteTitle", "Nergizce Tasarımlar");
        await next();
    }
}
