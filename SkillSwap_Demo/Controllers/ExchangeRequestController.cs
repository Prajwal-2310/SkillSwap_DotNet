
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;
using System.Security.Claims;

namespace SkillSwap_Demo.Controllers
{
    [Authorize]
    public class ExchangeRequestController : Controller
    {
        private readonly IExchangeRequestService _exchangeRequestService;
        private readonly IUserRepository _userRepository;
        private readonly IUserSkillRepository _userSkillRepository;

        public ExchangeRequestController(
            IExchangeRequestService exchangeRequestService,
            IUserSkillRepository userSkillRepository,
            IUserRepository userRepository)
        {
            _exchangeRequestService = exchangeRequestService;
            _userRepository = userRepository;
            _userSkillRepository = userSkillRepository;
        }

        // Populate dropdown lists for creating an exchange request
        private async Task PopulateCreateRequestDropdownsAsync(
            CreateExchangeRequestViewModel model)
        {
            // Get logged-in user ID
            var currentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return;

            // 1. Populate receiver dropdown
            var users = await _userRepository
                .GetActiveUsersExceptAsync(currentUserId);

            model.Receivers = users.Select(user => new SelectListItem
            {
                Value = user.Id,
                Text = user.FullName
            }).ToList();

            // 2. Populate offered skills of logged-in user
            var mySkills = await _userSkillRepository
                .GetByUserIdAsync(currentUserId);

            model.OfferedSkills = mySkills
                .Where(us => us.SkillType == SkillType.TEACH
                             && us.Skill.IsActive)
                .Select(us => new SelectListItem
                {
                    Value = us.SkillId.ToString(),
                    Text = us.Skill.Name
                })
                .ToList();

            // 3. Populate requested skills of selected receiver
            // 3. Populate requested skills of logged-in user (LEARN skills)
            model.RequestedSkills = mySkills
                .Where(us => us.SkillType == SkillType.LEARN
                             && us.Skill.IsActive)
                .Select(us => new SelectListItem
                {
                    Value = us.SkillId.ToString(),
                    Text = us.Skill.Name
                })
                .ToList();
        }

        // Create Request - GET
        [HttpGet]
        public async Task<IActionResult> Create(string? receiverId)
        {
            var model = new CreateExchangeRequestViewModel
            {
                ReceiverId = receiverId ?? string.Empty
            };

            await PopulateCreateRequestDropdownsAsync(model);

            return View(model);
        }

        // Create Request - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateExchangeRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCreateRequestDropdownsAsync(model);
                return View(model);
            }

            var result = await _exchangeRequestService
                .SendRequestAsync(model);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(SentRequests));
            }

            TempData["Error"] = result.Message;

            await PopulateCreateRequestDropdownsAsync(model);

            return View(model);
        }

        // Get Sent Requests
        [HttpGet]
        public async Task<IActionResult> SentRequests()
        {
            var requests = await _exchangeRequestService
                .GetSentRequestsAsync();

            return View(requests);
        }

        // Get Received Requests
        [HttpGet]
        public async Task<IActionResult> ReceivedRequests()
        {
            var requests = await _exchangeRequestService
                .GetReceivedRequestsAsync();

            return View(requests);
        }

        // Accept Request - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int requestId)
        {
            var result = await _exchangeRequestService
                .AcceptRequestAsync(requestId);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(ReceivedRequests));
        }

        // Reject Request - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int requestId)
        {
            var result = await _exchangeRequestService
                .RejectRequestAsync(requestId);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(ReceivedRequests));
        }

        // Cancel Request - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int requestId)
        {
            var result = await _exchangeRequestService
                .CancelRequestAsync(requestId);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(SentRequests));
        }
    }
}
