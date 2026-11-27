using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using USP_Demo_Web_API.Data;
using USP_Demo_Web_API.Models.Entity;

namespace USP_Demo_Web_API.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext dbcontext;

        public EmployeesController(ApplicationDbContext context)
        {
            dbcontext = context;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var employees = await dbcontext.Employees.ToListAsync();
            return View(employees);
        }

        // ADD - show form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ADD - save
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            employee.id = Guid.NewGuid();
            dbcontext.Employees.Add(employee);
            await dbcontext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // EDIT - show form
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var employee = await dbcontext.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // EDIT - save
        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, Employee employee)
        {
            if (id != employee.id) return NotFound();
            dbcontext.Employees.Update(employee);
            await dbcontext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var employee = await dbcontext.Employees.FindAsync(id);
            if (employee != null)
            {
                dbcontext.Employees.Remove(employee);
                await dbcontext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}