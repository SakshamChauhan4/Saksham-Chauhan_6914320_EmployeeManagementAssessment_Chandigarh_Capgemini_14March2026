using EmployeeProjectMgmt.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmployeeProjectMgmt.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite primary key for the join entity
            modelBuilder.Entity<EmployeeProject>()
                .HasKey(ep => new { ep.EmployeeId, ep.ProjectId });

            // Configure Employee → EmployeeProject relationship
            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Project → EmployeeProject relationship
            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Project)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(ep => ep.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Department → Employee one-to-many
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Engineering" },
                new Department { Id = 2, Name = "Design" },
                new Department { Id = 3, Name = "Marketing" }
            );

            modelBuilder.Entity<Project>().HasData(
                new Project { Id = 1, Title = "Project Alpha", Description = "Core platform development", StartDate = new DateTime(2024, 1, 15), EndDate = new DateTime(2024, 12, 31) },
                new Project { Id = 2, Title = "Project Beta", Description = "Mobile app redesign", StartDate = new DateTime(2024, 3, 1), EndDate = null },
                new Project { Id = 3, Title = "Project Gamma", Description = "Marketing automation", StartDate = new DateTime(2024, 6, 1), EndDate = new DateTime(2024, 11, 30) }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, Name = "Alice Johnson", Email = "alice@company.com", Position = "Senior Developer", DepartmentId = 1 },
                new Employee { Id = 2, Name = "Bob Smith", Email = "bob@company.com", Position = "UI Designer", DepartmentId = 2 },
                new Employee { Id = 3, Name = "Carol Williams", Email = "carol@company.com", Position = "Backend Developer", DepartmentId = 1 },
                new Employee { Id = 4, Name = "David Brown", Email = "david@company.com", Position = "Marketing Lead", DepartmentId = 3 }
            );

            modelBuilder.Entity<EmployeeProject>().HasData(
                new EmployeeProject { EmployeeId = 1, ProjectId = 1, AssignedDate = new DateTime(2024, 1, 15) },
                new EmployeeProject { EmployeeId = 1, ProjectId = 2, AssignedDate = new DateTime(2024, 3, 5) },
                new EmployeeProject { EmployeeId = 2, ProjectId = 2, AssignedDate = new DateTime(2024, 3, 1) },
                new EmployeeProject { EmployeeId = 3, ProjectId = 1, AssignedDate = new DateTime(2024, 2, 1) },
                new EmployeeProject { EmployeeId = 3, ProjectId = 3, AssignedDate = new DateTime(2024, 6, 15) },
                new EmployeeProject { EmployeeId = 4, ProjectId = 3, AssignedDate = new DateTime(2024, 6, 1) }
            );
        }
    }
}
