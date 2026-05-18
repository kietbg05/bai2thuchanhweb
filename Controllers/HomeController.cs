using Microsoft.AspNetCore.Mvc;

namespace Bai2_ASPNetCoreMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
