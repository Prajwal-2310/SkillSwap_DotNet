
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Controllers
{
    [Authorize]
    public class UserSkillController : Controller
    {
        private readonly IUserSkillService _userSkillService;
        private readonly ISkillService _skillService;

        public UserSkillController(
            IUserSkillService userSkillService,
            ISkillService skillService)
        {
            _userSkillService = userSkillService;
            _skillService = skillService;
        }

        // Get My Skills
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var skills = await _userSkillService.GetMySkillsAsync();

            return View(skills);
        }

        // Add New Skill - GET
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var activeSkills = await _skillService.GetActiveSkillsAsync();

            ViewBag.Skills = new SelectList(
                activeSkills, "Id", "Name");

            ViewBag.SkillTypes = new SelectList(
                Enum.GetValues<SkillType>().Select(x => new
                {
                    Value = (int)x,
                    Text = x.ToString()
                }),
                "Value", "Text");

            ViewBag.ProficiencyLevels = new SelectList(
                Enum.GetValues<ProficiencyLevel>().Select(x => new
                {
                    Value = (int)x,
                    Text = x.ToString()
                }),
                "Value", "Text");

            return View(new CreateUserSkillViewModel());
        }

        // Add New Skill - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateUserSkillViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var activeSkills = await _skillService.GetActiveSkillsAsync();

                ViewBag.Skills = new SelectList(
                    activeSkills, "Id", "Name", model.SkillId);

                ViewBag.SkillTypes = new SelectList(
                    Enum.GetValues<SkillType>().Select(x => new
                    {
                        Value = (int)x,
                        Text = x.ToString()
                    }),
                    "Value", "Text", (int)model.SkillType);

                ViewBag.ProficiencyLevels = new SelectList(
                    Enum.GetValues<ProficiencyLevel>().Select(x => new
                    {
                        Value = (int)x,
                        Text = x.ToString()
                    }),
                    "Value", "Text", (int)model.ProficiencyLevel);

                return View(model);
            }

            var userSkill = new UserSkill
            {
                SkillId = model.SkillId,
                SkillType = model.SkillType,
                ProficiencyLevel = model.ProficiencyLevel,
                Description = model.Description
            };

            var result = await _userSkillService.AddSkillAsync(userSkill);

            if (result.Success)
            {
                TempData["Success"] = result.Message;

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.Message);

            var skills = await _skillService.GetActiveSkillsAsync();

            ViewBag.Skills = new SelectList(
                skills, "Id", "Name", model.SkillId);

            ViewBag.SkillTypes = new SelectList(
                Enum.GetValues<SkillType>().Select(x => new
                {
                    Value = (int)x,
                    Text = x.ToString()
                }),
                "Value", "Text", (int)model.SkillType);

            ViewBag.ProficiencyLevels = new SelectList(
                Enum.GetValues<ProficiencyLevel>().Select(x => new
                {
                    Value = (int)x,
                    Text = x.ToString()
                }),
                "Value", "Text", (int)model.ProficiencyLevel);

            return View(model);
        }

        // Edit Existing Skill - GET
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userSkill = await _userSkillService.GetSkillByIdAsync(id);

            if (userSkill == null)
            {
                return NotFound("User skill not found.");
            }

            var model = new EditUserSkillViewModel
            {
                Id = userSkill.Id,
                SkillName = userSkill.Skill?.Name ?? string.Empty,
                SkillType = userSkill.SkillType,
                ProficiencyLevel = userSkill.ProficiencyLevel,
                Description = userSkill.Description
            };

            return View(model);
        }

        // Edit Existing Skill - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
     int id, EditUserSkillViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userSkill = new UserSkill
            {
                ProficiencyLevel = model.ProficiencyLevel,
                Description = model.Description
            };

            var result = await _userSkillService.UpdateSkillAsync(id, userSkill);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.Message);

            return View(model);
        }

        // Delete Existing Skill - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userSkillService.DeleteSkillAsync(id);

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
