using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers
{
    public class AccountController : Controller
    {
        // Hardcoded demo user
        private const string DemoUser = "admin";
        private const string DemoPass = "1234";

        // GET: /Account/Login
        public IActionResult Login() => View();

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            try
            {
                if (username == DemoUser && password == DemoPass)
                {
                    HttpContext.Session.SetString("User", username);
                    return RedirectToAction("Index", "Inventory");
                }

                TempData["ErrorMessage"] = "Invalid credentials";
                return View();
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Login error: {ex.Message}");
                TempData["ErrorMessage"] = "An unexpected error occurred. Please try again.";
                return View();
            }
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            try
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logout error: {ex.Message}");
                TempData["ErrorMessage"] = "An unexpected error occurred while logging out.";
                return RedirectToAction("Login");
            }
        }
    }
}
