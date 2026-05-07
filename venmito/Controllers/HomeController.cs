using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.RegularExpressions;
using venmito.Classes;
using venmito.Constants;
using venmito.Models;

namespace venmito.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionConstants.UserEmailKey)))
                return RedirectToAction(nameof(Index));

            return View();
        }

        [HttpPost]
        public IActionResult Login(AuthenticateRequest request)
        {
            var email = request.Email;

            ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));

            if (!Regex.IsMatch(email, GlobalConstants.EMAIL_REGEX_PATTERN))
            {
                ModelState.AddModelError(string.Empty, "Invalid email address. Please enter a valid email address");
                return View(request);
            }
            var domain = email.Split('@')[1];

            var isAllowed = email.Equals(AuthConstants.ALLOWED_EMAIL, StringComparison.OrdinalIgnoreCase) || domain.Contains(AuthConstants.ALLOWED_DOMAIN, StringComparison.OrdinalIgnoreCase);

            if (!isAllowed)
            {
                ModelState.AddModelError(string.Empty, "Access denied. Unauthorized email address.");
                return View(request);
            }

            HttpContext.Session.SetString(SessionConstants.UserEmailKey, request.Email!.Trim());
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        public IActionResult Index()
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
