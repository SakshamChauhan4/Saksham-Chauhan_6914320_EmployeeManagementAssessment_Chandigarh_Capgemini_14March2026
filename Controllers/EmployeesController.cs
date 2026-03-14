using EmployeeProjectMgmt.Data;
using EmployeeProjectMgmt.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeProjectMgmt.Controllers
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employees
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeProjects)
                    .ThenInclude(ep => ep.Project)
                .ToListAsync();

            return View(employees);
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeProjects)
                    .ThenInclude(ep => ep.Project)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (employee == null) return NotFound();

            // LINQ: Get all projects assigned to this employee
            var projects = employee.EmployeeProjects
                .Select(ep => new { ep.Project, ep.AssignedDate })
                .ToList();

            ViewBag.AssignedProjects = projects;

            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            ViewBag.DepartmentId = new SelectList(_context.Departments, "Id", "Name");
            ViewBag.AllProjects = _context.Projects.ToList();
            return View();
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,Position,DepartmentId")] Employee employee, int[] selectedProjects)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();

                // Assign selected projects
                if (selectedProjects != null)
                {
                    foreach (var projectId in selectedProjects)
                    {
                        _context.EmployeeProjects.Add(new EmployeeProject
                        {
                            EmployeeId = employee.Id,
                            ProjectId = projectId,
                            AssignedDate = DateTime.Today
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.DepartmentId = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            ViewBag.AllProjects = _context.Projects.ToList();
            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.EmployeeProjects)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return NotFound();

            ViewBag.DepartmentId = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            ViewBag.AllProjects = _context.Projects.ToList();
            ViewBag.AssignedProjectIds = employee.EmployeeProjects.Select(ep => ep.ProjectId).ToList();

            return View(employee);
        }

        // POST: Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Position,DepartmentId")] Employee employee, int[] selectedProjects)
        {
            if (id != employee.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);

                    // Remove old assignments
                    var existing = _context.EmployeeProjects.Where(ep => ep.EmployeeId == id);
                    _context.EmployeeProjects.RemoveRange(existing);

                    // Add new assignments
                    if (selectedProjects != null)
                    {
                        foreach (var projectId in selectedProjects)
                        {
                            _context.EmployeeProjects.Add(new EmployeeProject
                            {
                                EmployeeId = id,
                                ProjectId = projectId,
                                AssignedDate = DateTime.Today
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Employees.Any(e => e.Id == employee.Id))
                        return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.DepartmentId = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            ViewBag.AllProjects = _context.Projects.ToList();
            return View(employee);
        }

        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (employee == null) return NotFound();

            return View(employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
                _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
