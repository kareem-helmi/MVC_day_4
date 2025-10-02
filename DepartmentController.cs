using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;
using SchoolApp.ViewModels;

namespace SchoolApp.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly SchoolContext _context;

        public DepartmentController(SchoolContext context)
        {
            _context = context;
        }

        // ShowAll LifeCycle
        public IActionResult ShowAll()
        {
            var departments = _context.Departments
                                      .Include(d => d.Students)
                                      .ToList();
            return View(departments);
        }

        // ShowDetails(int id) LifeCycle
        public IActionResult ShowDetails(int id)
        {
            var dept = _context.Departments
                               .Include(d => d.Students)
                               .FirstOrDefault(d => d.Id == id);

            if (dept == null) return NotFound();

            return View(dept);
        }

        // Add (GET + POST) LifeCycle
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Department dept)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Add(dept);
                _context.SaveChanges();
                return RedirectToAction("ShowAll");
            }
            return View(dept);
        }

        // ShowDepartmentInfo using ViewModel
        public IActionResult ShowDepartmentInfo(int id)
        {
            var dept = _context.Departments
                               .Include(d => d.Students)
                               .FirstOrDefault(d => d.Id == id);

            if (dept == null) return NotFound();

            var vm = new DepartmentVM
            {
                DepartmentName = dept.Name,
                StudentNamesAbove25 = dept.Students
                                          .Where(s => s.Age > 25)
                                          .Select(s => s.Name)
                                          .ToList(),
                DepartmentState = dept.Students.Count > 50 ? "Main" : "Branch"
            };

            return View(vm);
        }
    }
}
