using KauLostAndFound.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace KauLostAndFound.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            string userName = "guest";
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                userName = User.Identity.Name ?? "guest";
            }
            SetCookies("userName", userName);
            SetCookies("browserName", Request.Headers["User-Agent"].ToString());
            SetSession("id", Guid.NewGuid().ToString());
            SetSession("username", userName);
            return View();
        }

        private void SetCookies(string cookieName, string cookieValue)
        {
            CookieOptions options = new CookieOptions();
            options.Expires = DateTime.Now.AddMinutes(30);
            Response.Cookies.Append(cookieName, cookieValue, options);

        }

        private void SetSession(string key, string value)
        {
            HttpContext.Session.SetString(key, value);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
