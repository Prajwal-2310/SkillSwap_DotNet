
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Controllers
{
    // Only authenticated users can access feedback functionality.
    [Authorize]
    public class FeedbackController : Controller
    {
        private readonly IFeedbackService _feedbackService;

        // Inject the feedback service.
        public FeedbackController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        // GET: Feedback/Create?learningSessionId=1
        // Displays the feedback submission form.
        [HttpGet]
        public async Task<IActionResult> Create(int learningSessionId)
        {
            var model = new CreateFeedbackViewModel
            {
                LearningSessionId = learningSessionId,
                Rating = 5
            };

            return View(model);
        }

        // POST: Feedback/Create
        // Validates and submits feedback.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateFeedbackViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _feedbackService.SubmitFeedbackAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(MyFeedback));
        }

        // GET: Feedback/MyFeedback
        // Displays feedback submitted by the logged-in user.
        [HttpGet]
        public async Task<IActionResult> MyFeedback()
        {
            var feedbacks = await _feedbackService.GetMyFeedbackAsync();

            return View(feedbacks);
        }

        // GET: Feedback/ReceivedFeedback
        // Displays approved feedback received by the logged-in user.
        [HttpGet]
        public async Task<IActionResult> ReceivedFeedback()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var feedbacks = await _feedbackService
                .GetReceivedFeedbackAsync(userId);

            return View(feedbacks);
        }

        // GET: Feedback/Details/5
        // Displays an individual feedback record.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var feedback = await _feedbackService.GetFeedbackByIdAsync(id);

            if (feedback == null)
            {
                TempData["Error"] = "Feedback not found.";
                return RedirectToAction(nameof(MyFeedback));
            }

            // Only the reviewer, reviewee or admin can access the details.
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            bool isAdmin = User.IsInRole("Admin");

            if (feedback.ReviewerId != currentUserId &&
                feedback.RevieweeId != currentUserId &&
                !isAdmin)
            {
                return Forbid();
            }

            return View(feedback);
        }
    }
}
