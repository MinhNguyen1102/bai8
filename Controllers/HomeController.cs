using Microsoft.AspNetCore.Mvc;

namespace Bai8.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
