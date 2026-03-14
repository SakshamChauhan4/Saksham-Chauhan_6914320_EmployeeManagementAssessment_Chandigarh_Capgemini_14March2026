using EmployeeProjectMgmt.Data;
using EmployeeProjectMgmt.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeProjectMgmt.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Projects
        public async Task<IActionResult> Index()
        {
            var projects = await _context.Projects
                .Include(p => p.EmployeeProjects)
                    .ThenInclude(ep => ep.Employee)
                .ToListAsync();

            return View(projects);
        }

        // GET: Projects/Details/5
        // LINQ: Get all employees working on a specific project
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects
                .Include(p => p.EmployeeProjects)
                    .ThenInclude(ep => ep.Employee)
                        .ThenInclude(e => e.Department)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (project == null) return NotFound();

            // LINQ: Get all employees working on this project
            var employees = project.EmployeeProjects
                .Select(ep => new { ep.Employee, ep.AssignedDate })
                .ToList();

            ViewBag.AssignedEmployees = employees;

            return View(project);
        }

        // GET: Projects/Create
        public IActionResult Create()
        {
            ViewBag.AllEmployees = _context.Employees.Include(e => e.Department).ToList();
            return View();
        }

        // POST: Projects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,StartDate,EndDate")] Project project, int[] selectedEmployees)
        {
            if (ModelState.IsValid)
            {
                _context.Add(project);
                await _context.SaveChangesAsync();

                // Assign selected employees
                if (selectedEmployees != null)
                {
                    foreach (var employeeId in selectedEmployees)
                    {
                        _context.EmployeeProjects.Add(new EmployeeProject
                        {
                            EmployeeId = employeeId,
                            ProjectId = project.Id,
                            AssignedDate = DateTime.Today
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.AllEmployees = _context.Employees.Include(e => e.Department).ToList();
            return View(project);
        }

        // GET: Projects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects
                .Include(p => p.EmployeeProjects)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null) return NotFound();

            ViewBag.AllEmployees = _context.Employees.Include(e => e.Department).ToList();
            ViewBag.AssignedEmployeeIds = project.EmployeeProjects.Select(ep => ep.EmployeeId).ToList();

            return View(project);
        }

        // POST: Projects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,StartDate,EndDate")] Project project, int[] selectedEmployees)
        {
            if (id != project.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(project);

                    // Remove old assignments
                    var existing = _context.EmployeeProjects.Where(ep => ep.ProjectId == id);
                    _context.EmployeeProjects.RemoveRange(existing);

                    // Add new assignments
                    if (selectedEmployees != null)
                    {
                        foreach (var employeeId in selectedEmployees)
                        {
                            _context.EmployeeProjects.Add(new EmployeeProject
                            {
                                EmployeeId = employeeId,
                                ProjectId = id,
                                AssignedDate = DateTime.Today
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Projects.Any(e => e.Id == project.Id))
                        return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.AllEmployees = _context.Employees.Include(e => e.Department).ToList();
            return View(project);
        }

        // GET: Projects/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects
                .FirstOrDefaultAsync(m => m.Id == id);

            if (project == null) return NotFound();

            return View(project);
        }

        // POST: Projects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
                _context.Projects.Remove(project);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
