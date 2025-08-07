using Microsoft.AspNetCore.Mvc;
using Project_ITI.Context;
using Project_ITI.Models;

namespace Project_ITI.Controllers
{
    public class UserController : Controller
    {
        CompanyContext db = new CompanyContext();

        // GET: Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        public IActionResult Register(User user)
        {
            var existEmail = db.Users.FirstOrDefault(u => u.Email == user.Email);
            if (existEmail != null)
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(user);
            }

            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Please correct the errors and try again.");
            return View(user);
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                return RedirectToAction("Index", "Product");
            }

            ViewBag.LoginError = "Invalid Email or Password";
            return View();
        }
    }
}
