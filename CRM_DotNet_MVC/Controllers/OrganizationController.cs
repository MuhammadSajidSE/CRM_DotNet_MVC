using Microsoft.AspNetCore.Mvc;

namespace PersonalCRM.Controllers
{
    public class OrganizationController : Controller
    {
        public IActionResult OrganizationDashboard()
        {
            return PartialView("_OrgainzationHome");
        }

        public IActionResult OrganizationAllTask()
        {
            return PartialView("_AllTasks");
        }
        public IActionResult OrganizationAllEmployee()
        {
            return PartialView("_ListEmployee");
        }
        public IActionResult OrganizationMonthlyProgress()
        {
            return PartialView("_Monthly");
        }
        public IActionResult OrganizationAllProject()
        {
            return PartialView("_Allproject");
        }
        public IActionResult OrganizationDetailProject()
        {
            return PartialView("_DetailProject");
        }
    }
}
