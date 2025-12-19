using CRM_DotNet_MVC.Models;
using System.ComponentModel.DataAnnotations;

public class Organization
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string OrganizationName { get; set; }

    [Required]
    public string Working { get; set; }

    [Required]
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public ICollection<ProjectManager> ProjectManagers { get; set; } = new List<ProjectManager>();
    public Owner Owners { get; set; }
}
