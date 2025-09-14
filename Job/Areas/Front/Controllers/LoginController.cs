using Microsoft.AspNetCore.Mvc;

namespace Job.Areas.Front.Controllers
{
    public class LoginController : Controller
    {
        
        public IActionResult Index()
        {
            return View();
        }
    }
}
