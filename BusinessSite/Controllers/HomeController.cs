using Microsoft.AspNetCore.Mvc;

namespace BusinessSite.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
