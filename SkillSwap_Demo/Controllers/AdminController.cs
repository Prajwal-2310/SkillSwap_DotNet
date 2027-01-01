
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminUserService _adminUserService;
        private readonly IFeedbackService _feedbackService;

        public AdminController(
            IAdminUserService adminUserService,
            IFeedbackService feedbackService)
        {
            _adminUserService = adminUserService;
            _feedbackService = feedbackService;
        }

        // ==========================================
        // USER MANAGEMENT
        // ==========================================

        // GET: Admin/Users
        // Displays all registered users.
        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = await _adminUserService.GetAllUsersAsync();

            return View(users);
        }

        // GET: Admin/UserDetails/userId
        // Displays details of a selected user.
        [HttpGet]
        public async Task<IActionResult> UserDetails(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var user = await _adminUserService.GetUserByIdAsync(id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: Admin/ToggleUserStatus/userId
        // Activates or deactivates a user account.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var result = await _adminUserService.ToggleUserStatusAsync(id);

            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Users));
        }

        // ==========================================
        // FEEDBACK MODERATION
        // ==========================================

        // GET: Admin/Feedbacks
        // Displays all feedback records for Admin review.
        [HttpGet]
        public async Task<IActionResult> Feedbacks()
        {
            var feedbacks = await _feedbackService.GetAllFeedbackAsync();

            return View(feedbacks);
        }

        // GET: Admin/ModerateFeedback/1
        // Displays the feedback moderation form.
        [HttpGet]
        public async Task<IActionResult> ModerateFeedback(int id)
        {
            var feedback = await _feedbackService.GetFeedbackByIdAsync(id);

            if (feedback == null)
                return NotFound();

            // Only pending feedback can be moderated.
            if (feedback.Status.ToString() != "PENDING")
            {
                TempData["Error"] = "This feedback has already been moderated.";
                return RedirectToAction(nameof(Feedbacks));
            }

            var model = new FeedbackModerationViewModel
            {
                FeedbackId = feedback.Id
            };

            ViewBag.Feedback = feedback;

            return View(model);
        }

        // POST: Admin/ModerateFeedback/1
        // Approves or rejects submitted feedback.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModerateFeedback(
            int id,
            FeedbackModerationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Feedback =
                    await _feedbackService.GetFeedbackByIdAsync(id);

                return View(model);
            }

            // Ensure the route ID and submitted feedback ID match.
            if (id != model.FeedbackId)
                return BadRequest();

            var result = await _feedbackService
                .ModerateFeedbackAsync(id, model);

            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Feedbacks));
        }

        // Admin Dashboard
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
