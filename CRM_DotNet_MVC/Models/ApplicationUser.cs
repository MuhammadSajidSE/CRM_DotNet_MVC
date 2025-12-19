using Microsoft.AspNetCore.Identity;

namespace CRM_DotNet_MVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public Employee? Employee { get; set; }
        public Owner? Owner { get; set; }
        public ProjectManager? ProjectManager { get; set; }
    }
}
