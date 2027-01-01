
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Controllers
{
    [Authorize]
    public class UserReportController : Controller
    {
        private readonly IUserReportService _reportService;

        public UserReportController(IUserReportService reportService)
        {
            _reportService = reportService;
        }

        // GET: UserReport/Create?feedbackId=1
        // Displays the report submission form.
        [HttpGet]
        public IActionResult Create(int feedbackId)
        {
            if (feedbackId <= 0)
                return NotFound();

            var model = new CreateUserReportViewModel
            {
                FeedbackId = feedbackId
            };

            return View(model);
        }

        // POST: UserReport/Create
        // Submits a report against feedback.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserReportViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _reportService.SubmitReportAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(MyReports));
        }

        // GET: UserReport/MyReports
        // Displays reports submitted by the logged-in user.
        [HttpGet]
        public async Task<IActionResult> MyReports()
        {
            var reports = await _reportService.GetMyReportsAsync();

            return View(reports);
        }

        // GET: UserReport/Details/1
        // Users can view only their own reports.
        // Admins can view any report.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var report = await _reportService.GetReportByIdAsync(id);

            if (report == null)
                return NotFound();

            string? currentUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            bool isAdmin = User.IsInRole("Admin");
            bool isOwner = report.ReportedByUserId == currentUserId;

            if (!isAdmin && !isOwner)
                return Forbid();

            return View(report);
        }

        // GET: UserReport/AllReports
        // Admin-only report moderation list.
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> AllReports()
        {
            var reports = await _reportService.GetAllReportsAsync();

            return View(reports);
        }

        // GET: UserReport/Moderate/1
        // Admin-only moderation form.
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Moderate(int id)
        {
            var report = await _reportService.GetReportByIdAsync(id);

            if (report == null)
                return NotFound();

            var model = new ReportStatusUpdateViewModel
            {
                Status = report.Status,
                ResolutionNote = report.ResolutionNote
            };

            ViewBag.Report = report;

            return View(model);
        }

        // POST: UserReport/Moderate/1
        // Admin updates the report status.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Moderate(
            int id,
            ReportStatusUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Report = await _reportService.GetReportByIdAsync(id);
                return View(model);
            }

            var result = await _reportService.UpdateReportStatusAsync(id, model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                ViewBag.Report = await _reportService.GetReportByIdAsync(id);
                return View(model);
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(AllReports));
        }
    }
}
