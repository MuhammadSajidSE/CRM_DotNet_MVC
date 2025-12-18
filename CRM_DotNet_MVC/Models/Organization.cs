using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_DotNet_MVC.Models
{
    public class Organization
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string OrganizationName { get; set; }

        [Required]
        public string Working { get; set; }
        [Required]
        public string UserId { get; set; }
        public ICollection<Employee> Employees { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
    }
}
