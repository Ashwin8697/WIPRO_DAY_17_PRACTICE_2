using DemoMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class StudentController : Controller
    {
        // Shows Form (GET)
        public IActionResult Index()
        {
            return View();
        }

        // For Form Submission (POST)
        [HttpPost]
        public IActionResult Index(StudentModel student)
        {
            // Model binding happens here
            return View(student);
        }
    }
}
