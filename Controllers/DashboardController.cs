using EmployeeProjectMgmt.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeProjectMgmt.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Dashboard
        // Shows project title, assigned employees, and their department names
        public async Task<IActionResult> Index()
        {
            var projects = await _context.Projects
                .Include(p => p.EmployeeProjects)
                    .ThenInclude(ep => ep.Employee)
                        .ThenInclude(e => e.Department)
                .OrderBy(p => p.Title)
                .ToListAsync();

            // LINQ: Employee count per department for summary stats
            var deptStats = await _context.Departments
                .Select(d => new
                {
                    DepartmentName = d.Name,
                    EmployeeCount = d.Employees.Count
                })
                .ToListAsync();

            ViewBag.DeptStats = deptStats;

            return View(projects);
        }
    }
}
