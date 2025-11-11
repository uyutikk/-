using Microsoft.AspNetCore.Mvc;

namespace ElectronicLibraryAdmin.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Books");
            }
            return RedirectToAction("Login", "Account");
        }
    }
}