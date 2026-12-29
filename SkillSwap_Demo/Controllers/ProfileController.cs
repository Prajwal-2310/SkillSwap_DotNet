
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SkillSwap_Demo.DTOs.User;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUserService _userService;

        public ProfileController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: Profile
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var profile = await _userService.GetProfileAsync(userId);

            if (profile == null)
                return NotFound();

            return View(profile);
        }

        // GET: Edit Profile
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var profile = await _userService.GetProfileAsync(userId);

            if (profile == null)
                return NotFound();

            var dto = new UpdateProfileDto
            {
                FullName = profile.FullName,
                Location = profile.Location,
                LearningMode = profile.LearningMode,
                Availability = profile.Availability
            };

            return View(dto);
        }

        // POST: Edit Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProfileDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _userService.UpdateProfileAsync(userId, dto);

            if (result == null)
                return NotFound();

            TempData["SuccessMessage"] = "Profile updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Change Password
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: Change Password
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            try
            {
                var result = await _userService.ChangePasswordAsync(
                    userId, dto);

                if (!result)
                    return NotFound();

                TempData["SuccessMessage"] =
                    "Password changed successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }
    }
}
