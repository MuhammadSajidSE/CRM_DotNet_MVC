using Microsoft.AspNetCore.Mvc;

namespace PersonalCRM.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult EmployeeDashboard()
        {
            return PartialView("_EmployeeHome");
        }

        public IActionResult EmployeeAttendence()
        {
            return PartialView("_Attendence");
        }
        public IActionResult EmployeeProfile()
        {
            return PartialView("_Profile");
        }
        public IActionResult EmployeeSalary()
        {
            return PartialView("_Salary");
        }
        public IActionResult EmployeeTask()
        {
            return PartialView("_EmployeeTask");
        }

    }
}
