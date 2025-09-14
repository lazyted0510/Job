using Job.Models;
using Job.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NuGet.Protocol.Events;
using System.Text.Json;

namespace Job.Areas.Back.Controllers
{
    [Area("Back")]
    public class ManagerController : Controller
    {

        public IActionResult List(MKeywordViewModel vm)
        {

            //if (HttpContext.Session.Keys.Contains(CDictionary.SK_LOGINED_USER))
            string keyword = vm.txtKeyword;
            bool isInt = int.TryParse(keyword, out int pid);
            JobDbContext db = new JobDbContext();
            IEnumerable<Manager> datas = null;
            if (string.IsNullOrEmpty(keyword))
            {
                datas = from p in db.Managers select p;
            }
            else
            {
                datas = db.Managers.Where(m => m.ManagerName.Contains(keyword) ||
                isInt && m.PermissionId == pid || m.PermissionName.Contains(keyword));
            }


            return View(datas);

        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Manager m)
        {
            JobDbContext db = new JobDbContext();
            db.Managers.Add(m);
            db.SaveChanges();
            return RedirectToAction("home");
        }

        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("home");
            }
            JobDbContext db = new JobDbContext();
            Manager manager = db.Managers.FirstOrDefault(m => m.ManagerId == id);
            if (manager == null)
                return RedirectToAction("home");
            return View(manager);
        }
        [HttpPost]
        public IActionResult Edit(Manager m)
        {
            JobDbContext db = new JobDbContext();
            Manager managerDB = db.Managers.FirstOrDefault(M => M.ManagerId == m.ManagerId);
            if (managerDB == null)
                return RedirectToAction("List");
            managerDB.ManagerName = m.ManagerName;
            managerDB.Account = m.Account;
            managerDB.Password = m.Password;
            managerDB.PermissionId = m.PermissionId;
            managerDB.PermissionName = m.PermissionName;
            if (managerDB.ManagerName == null || managerDB.Account == null || managerDB.Password == null || managerDB.PermissionId == null
              || managerDB.PermissionName == null)
                return View(m);
            db.SaveChanges();
            return RedirectToAction("List");


        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("List");
            JobDbContext DB = new JobDbContext();
            Manager manager = DB.Managers.FirstOrDefault(M=>M.ManagerId == id);
            if (manager == null)
                return RedirectToAction("List");
            DB.Managers.Remove(manager);
            DB.SaveChanges();  

            return RedirectToAction("List");
        }
    }
}
