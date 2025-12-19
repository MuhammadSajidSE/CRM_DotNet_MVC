using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_DotNet_MVC.Models
{
    public class Project
    {
        public int Id { get; set; }
        public int ProjectTitle { get; set; }
        public int amount { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public int ClinetId { get; set; }
        [ForeignKey("ClinetId")]
        public Client? Client { get; set; }
        public int OrganizationId { get; set; }
        [ForeignKey("OrganizationId")]
        public Organization Organization { get; set; }
        public int ProjectManagerId { get; set; }
        [ForeignKey("ProjectManagerId")]
        public ProjectManager ProjectManager { get; set; }  
        public virtual ApplicationUser User { get; set; }
    }
}
