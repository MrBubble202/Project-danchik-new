using Microsoft.AspNetCore.Mvc;

namespace Project_danchik.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
