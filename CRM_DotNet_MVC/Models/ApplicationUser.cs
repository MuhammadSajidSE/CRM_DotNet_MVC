using Microsoft.AspNetCore.Identity;

namespace CRM_DotNet_MVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public Employee? Employee { get; set; }
        public Organization? Organization { get; set; }
    }
}
