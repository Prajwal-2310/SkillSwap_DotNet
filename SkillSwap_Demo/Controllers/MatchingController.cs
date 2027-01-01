using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.Services.Interfaces;
using System.Security.Claims;

namespace SkillSwap_Demo.Controllers
{
    [Authorize]
    public class MatchingController : Controller
    {
        private readonly IMatchingService _matchingService;
        public MatchingController(IMatchingService matchingService)
        {
            _matchingService = matchingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return RedirectToAction("Login", "Account");
            }

            var matches = await _matchingService.GetMatchesAsync(currentUserId);

            return View(matches);
        }
    }
}
