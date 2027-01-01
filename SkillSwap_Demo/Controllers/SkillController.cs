
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo.Controllers
{
    [Authorize]
    public class SkillController : Controller
    {
        private readonly ISkillService _skillService;

        public SkillController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        //Get All skill
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var skills = await _skillService.GetAllSkillsAsync();

            return View(skills);
        }

        //Get Skill by Id
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var skill = await _skillService.GetSkillByIdAsync(id);

            if (skill == null)
            {
                return NotFound("Skill Not Found");
            }

            return View(skill);
        }

        //Create skill
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Skill skill)
        {
            if (!ModelState.IsValid)
            {
                return View(skill);
            }

            var newSkill = await _skillService.CreateSkillAsync(skill);

            // Check success from service layer
            if (newSkill.Success)
            {
                TempData["Success"] = newSkill.Message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                newSkill.Message
            );

            return View(skill);
        }

        //Edit Skill
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var skill = await _skillService.GetSkillByIdAsync(id);

            if (skill == null)
            {
                return NotFound("Skill Not Exist!!");
            }

            return View(skill);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Skill skill)
        {
            if (!ModelState.IsValid)
            {
                return View(skill);
            }

            var editSkill = await _skillService.UpdateSkillAsync(id, skill);

            if (editSkill.Success)
            {
                TempData["Success"] = editSkill.Message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty, editSkill.Message);

            return View(skill);
        }

        //Toggle Status
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var result = await _skillService.ToggleSkillStatusAsync(id);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
