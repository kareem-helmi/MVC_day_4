using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Controllers
{
    public class StudentController : Controller
    {
        private readonly SchoolContext _context;

        public StudentController(SchoolContext context)
        {
            _context = context;
        }

        // GET: All Students
        public IActionResult GetAll()
        {
            var students = _context.Students
                                   .Include(s => s.Department)
                                   .ToList();
            return View(students);
        }

        // GET: Student By Id
        public IActionResult GetById(int id)
        {
            var student = _context.Students
                                  .Include(s => s.Department)
                                  .FirstOrDefault(s => s.Id == id);

            if (student == null) return NotFound();

            return View(student);
        }

        // GET: Add Student
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Departments = _context.Departments.ToList();
            return View();
        }

        // POST: Add Student
        [HttpPost]
        public IActionResult Add(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                return RedirectToAction("GetAll");
            }
            ViewBag.Departments = _context.Departments.ToList();
            return View(student);
        }

        // GET: Edit Student
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();

            ViewBag.Departments = _context.Departments.ToList();
            return View(student);
        }

        // POST: Edit Student
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Update(student);
                _context.SaveChanges();
                return RedirectToAction("GetAll");
            }
            ViewBag.Departments = _context.Departments.ToList();
            return View(student);
        }

        // Delete Student
        public IActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            _context.SaveChanges();

            return RedirectToAction("GetAll");
        }
    }
}
