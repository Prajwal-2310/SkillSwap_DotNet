
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Controllers
{
    // Only authenticated users can access learning session features.
    [Authorize]
    public class LearningSessionController : Controller
    {
        private readonly ILearningSessionService _learningSessionService;

        // Inject the Learning Session service.
        public LearningSessionController(
            ILearningSessionService learningSessionService)
        {
            _learningSessionService = learningSessionService;
        }

        // GET: LearningSession/MySessions
        // Displays all sessions involving the logged-in user.
        [HttpGet]
        public async Task<IActionResult> MySessions()
        {
            var sessions = await _learningSessionService.GetMySessionsAsync();

            return View(sessions);
        }

        // GET: LearningSession/Create
        // Displays the form for creating a learning session.
        [HttpGet]
        public IActionResult Create(int exchangeRequestId)
        {
            var model = new CreateLearningSessionViewModel
            {
                ExchangeRequestId = exchangeRequestId,
                ScheduledDate = DateTime.Now.AddDays(1),
                Duration = 60
            };

            return View(model);
        }

        // POST: LearningSession/Create
        // Validates the submitted form and creates the session.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateLearningSessionViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _learningSessionService.CreateSessionAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(MySessions));
        }

        // GET: LearningSession/Details/5
        // Displays details of a particular session.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var session = await _learningSessionService.GetSessionByIdAsync(id);

            if (session == null)
            {
                TempData["Error"] = "Learning session not found or access denied.";
                return RedirectToAction(nameof(MySessions));
            }

            return View(session);
        }

        // GET: LearningSession/Edit/5
        // Loads an existing scheduled session for editing.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var session = await _learningSessionService.GetSessionByIdAsync(id);

            if (session == null)
            {
                TempData["Error"] = "Learning session not found or access denied.";
                return RedirectToAction(nameof(MySessions));
            }

            // Only scheduled sessions can be edited.
            if (session.Status != LearningSessionStatus.SCHEDULED)
            {
                TempData["Error"] = "Only scheduled sessions can be edited.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Map session details into the Edit ViewModel.
            var model = new EditLearningSessionViewModel
            {
                Id = session.Id,
                Title = session.Title,
                ScheduledDate = session.ScheduledDate,
                Duration = session.Duration,
                LearningMode = session.LearningMode,
                Notes = session.Notes
            };

            return View(model);
        }

        // POST: LearningSession/Edit
        // Updates an existing learning session.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            EditLearningSessionViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _learningSessionService.UpdateSessionAsync(id, model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: LearningSession/ConfirmCompletion/5
        // Records the logged-in participant's completion confirmation.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmCompletion(int id)
        {
            var result = await _learningSessionService.ConfirmCompletionAsync(id);

            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: LearningSession/Cancel/5
        // Cancels a scheduled learning session.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _learningSessionService.CancelSessionAsync(id);

            if (result.Success)
                TempData["Success"] = result.Message;
            else
                TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
