
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.DTOs.Auth;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        // ==========================================
        // REGISTRATION
        // ==========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = new RegisterUserDto
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password,
                Location = model.Location,
                LearningMode = model.LearningMode,
                Availability = model.Availability
            };

            var result = await _authService.RegisterAsync(dto);

            if (result.Succeeded)
            {
                TempData["Success"] = "Registration Successful.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // ==========================================
        // LOGIN
        // ==========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            // Redirect authenticated users to their respective dashboards.
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Dashboard", "Admin");

                return RedirectToAction("Dashboard", "User");
            }

            return View("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel loginModel)
        {
            if (!ModelState.IsValid)
            {
                return View(loginModel);
            }

            var result = await _authService.LoginAsync(loginModel);

            if (result)
            {
                // Redirect according to the authenticated user's role.
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Dashboard", "Admin");
                }

                if (User.IsInRole("User"))
                {
                    return RedirectToAction("Dashboard", "User");
                }

                await _authService.LogoutAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Your account does not have a valid application role."
                );
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Login failed. Check your email and password, or account status."
                );
            }

            return View(loginModel);
        }

        // ==========================================
        // LOGOUT
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();

            return RedirectToAction("Login", "Account");
        }
    }
}
