using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_DotNet_MVC.Models
{
    public class ProjectManager
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
        public int OrganizationId { get; set; }
        [ForeignKey("OrganizationId")]
        public Organization Organization { get; set; }
    }
}
