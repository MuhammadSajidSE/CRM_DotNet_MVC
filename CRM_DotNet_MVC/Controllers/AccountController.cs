using Microsoft.AspNetCore.Mvc;

namespace CRM_DotNet_MVC.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult OrganizationReistration()
        {
            return PartialView("_registrationorganization");
        }

        public IActionResult Login()
        {
            return PartialView("_loginpartial");
        }

        public IActionResult EmployeeRegistration()
        {
            return PartialView("_signupemployeepartial");
        }
    }
}
