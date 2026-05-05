using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductMangamentSystem.Models;
using Student_Management_System.Data;
using System.Diagnostics;

namespace ProductMangamentSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(Login login)
        {
            Console.WriteLine("Login method hit");

            if (ModelState.IsValid)
            {
                if (login.Email == "aj@gmail.com" && login.Password == "Aj@123")
                {
                    return RedirectToAction("Admin", "Home");
                }
                else
                {
                    Console.WriteLine("Error throw");
                    // Add error message
                    ModelState.AddModelError("", "Invalid email or password");
                }
            }

            // Return same view with entered data
            return View("Index", login);
        }


        public IActionResult Admin()
        {
            return View();
        }
      

        public IActionResult ChangePassword()
        {
            return View();
        }


        public IActionResult Product()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
