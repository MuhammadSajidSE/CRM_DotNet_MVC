using Microsoft.AspNetCore.Mvc;

namespace PersonalCRM.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SignupEmployee()
        {
            return PartialView("_signupEmployee");
        }
        public IActionResult SignupOrganization()
        {
            return PartialView("_signupOrganization");
        }
        public IActionResult Login()
        {
            return PartialView("_login");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(); 
        }
    }
}
