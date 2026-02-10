using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers
{
    // DashboardController handles dashboard-related pages
    // This controller is accessible only after admin login

    public class DashboardController : Controller
    {
        // DASHBOARD HOME PAGE
        public IActionResult Index()
        {
            // Check whether admin session exists
            // If session is null, user is not logged in
            if (HttpContext.Session.GetString("AdminUser") == null)
                // Redirect unauthorized users to Login page
                return RedirectToAction("Login", "Account");
            // If session exists, allow access to Dashboard view
            return View();
        }
    }
}
