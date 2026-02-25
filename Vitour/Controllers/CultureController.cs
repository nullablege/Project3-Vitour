using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Vitour.Controllers
{
    public class CultureController : Controller
    {
        [HttpGet]
        public IActionResult Set(string culture, string returnUrl = "/")
        {
            if (!Url.IsLocalUrl(returnUrl)) returnUrl = "/";

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    HttpOnly = false,   
                    Secure = true,
                    SameSite = SameSiteMode.Lax
                });

            return LocalRedirect(returnUrl);
        }

    }
}
