using InventoryManagement.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace InventoryManagement.Controllers
{
    //Handles Login & Logout 
    //Inherits from controller --> returns views,access httpcontext
    public class AccountController : Controller
    {
        //stores db connection
        private readonly AppDbContext _context;

        // Constructor Injection
        // AppDbContext is automatically injected by ASP.NET Core
        public AccountController(AppDbContext context)
        {
            _context = context;
        }


        // LOGIN PAGE (GET)
        // Displays the login page UI
        // URL: /Account/Login
        public IActionResult Login()
        {
            return View(); // Returns Login.cshtml
        }

        // LOGIN FORM SUBMISSION (POST)
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Check if username and password exist in AdminUsers table
            var admin = _context.AdminUsers
                .FirstOrDefault(a => a.Username == username && a.Password == password);

            // If admin is found (valid login)
            if (admin != null)
            {
                // Store logged-in admin username in session
                HttpContext.Session.SetString("AdminUser", admin.Username);

                // Redirect to Dashboard after successful login
                return RedirectToAction("Index", "Dashboard");
            }
            // If login fails, show error message
            ViewBag.Error = "Invalid username or password";

            // Reload login page with error message
            return View();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            // Clear all session values
            HttpContext.Session.Clear();
            
            // Redirect back to Login page
            return RedirectToAction("Login");
        }
    }
}
