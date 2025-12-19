using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CRM_DotNet_MVC.Models
{
    public class AppDbcontext : IdentityDbContext<ApplicationUser>
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Organization> Organization { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Client> clients { get; set; }
        public DbSet<Task> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Employee → Organization
            builder.Entity<Employee>()
                .HasOne(e => e.Organization)
                .WithMany(o => o.Employees)
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProjectManager → Organization
            builder.Entity<ProjectManager>()
                .HasOne(pm => pm.Organization)
                .WithMany(o => o.ProjectManagers)
                .HasForeignKey(pm => pm.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Project → ProjectManager
            builder.Entity<Project>()
                .HasOne(p => p.ProjectManager)
                .WithMany()
                .HasForeignKey(p => p.ProjectManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Project → Organization (optional, keep CASCADE if desired)
            builder.Entity<Project>()
                .HasOne(p => p.Organization)
                .WithMany()
                .HasForeignKey(p => p.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Project → Client
            builder.Entity<Project>()
                .HasOne(p => p.Client)
                .WithMany()
                .HasForeignKey(p => p.ClinetId)
                .OnDelete(DeleteBehavior.Cascade);




        }


    }
}
