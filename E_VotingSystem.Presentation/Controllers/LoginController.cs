using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using E_VotingSystem.Service.Interfaces;

namespace E_VotingSystem.Presentation.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUserService _userService;

        public LoginController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(); // Login form view: Views/Login/Index.cshtml
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _userService.AuthenticateAsync(username, password);
            if (user == null)
            {
                TempData["Error"] = "Invalid username or password";
                return RedirectToAction("Index");
            }

            // Store user info in session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", user.Role.ToString());
            HttpContext.Session.SetString("Username", user.Username);

            return RedirectToAction("Index", "Voting");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
