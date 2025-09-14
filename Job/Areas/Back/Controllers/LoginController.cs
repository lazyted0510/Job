using Job.Models;
using Job.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Job.Areas.Back.Controllers
{
    [Area("Back")]
    public class LoginController : Controller
    {

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(CLoginViewModel vm)
        {
            JobDbContext db = new JobDbContext();
            Manager m = db.Managers.FirstOrDefault(m => m.Account == vm.txtAccount && m.Password == vm.txtPassword);
            if (m == null)
                return View();
            if (!m.Password.Equals(vm.txtPassword))
                return View();
            string json = JsonSerializer.Serialize(m);
            HttpContext.Session.SetString(CDictionary.SK_LOGINED_USER, json);  
            return RedirectToAction("List", "Manager");
        }

        public IActionResult home()
        {
            
                return View();
            
        }

     
      
    }
}
