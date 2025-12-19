using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_DotNet_MVC.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime StartDate { get; set; }
        public bool IsCompleted { get; set; }
        public int ProjectId { get; set; }
        public int ClinetId { get; set; }
        [ForeignKey("ProjectId")]
        public Project? Project { get; set; }
        [ForeignKey("ClinetId")]
        public Client? Client { get; set; } 
    }
}
