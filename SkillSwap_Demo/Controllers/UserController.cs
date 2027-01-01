
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Controllers
{
    [Authorize(Roles = "User")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        //User Dashboard
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }

        //Get Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var result = await _userService.GetMyProfileAsync();

            if (result == null)
            {
                return NotFound("User profile not found.");
            }

            return View("Profile", result);
        }

        //Edit Profile
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userService.GetMyProfileAsync();

            if (user == null)
            {
                return NotFound("User profile not found.");
            }

            EditProfileViewModel model = new EditProfileViewModel
            {
                FullName = user.FullName,
                Location = user.Location,
                LearningMode = user.LearningMode,
                Availability = user.Availability
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _userService.UpdateMyProfileAsync(model);

            if (result)
            {
                TempData["Success"] = "Profile updated successfully.";

                return RedirectToAction("Profile");
            }

            ModelState.AddModelError(
                string.Empty,
                "Unable to update your profile. Please try again."
            );

            return View(model);
        }

        //Change Password
        [HttpGet]
        public IActionResult ChangePassword()
        {
            var model = new ChangePasswordViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _userService.ChangePasswordAsync(model);

            if (result)
            {
                TempData["Success"] = "Password Changed successfully.";

                return RedirectToAction("Profile");
            }

            ModelState.AddModelError(
                string.Empty,
                "Incorrect current password. Please enter your correct current password."
            );

            return View(model);
        }
    }
}
