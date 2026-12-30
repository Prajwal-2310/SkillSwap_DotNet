
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SkillSwap_Demo.DTOs.Skill;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo.Controllers
{
    [Authorize]
    public class MySkillsController : Controller
    {
        private readonly IUserSkillService _userSkillService;
        private readonly ISkillService _skillService;

        public MySkillsController(
            IUserSkillService userSkillService,
            ISkillService skillService)
        {
            _userSkillService = userSkillService;
            _skillService = skillService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            var skills = await _userSkillService.GetMySkillsAsync(userId);

            return View(skills);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadActiveSkillsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddUserSkillDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadActiveSkillsAsync();
                return View(dto);
            }

            var result = await _userSkillService.AddAsync(
                GetCurrentUserId(), dto);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                await LoadActiveSkillsAsync();
                return View(dto);
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userSkill = await _userSkillService.GetByIdAsync(
                id, GetCurrentUserId());

            if (userSkill == null)
                return NotFound();

            var dto = new UpdateUserSkillDto
            {
                SkillType = userSkill.SkillType,
                ProficiencyLevel = userSkill.ProficiencyLevel,
                Description = userSkill.Description
            };

            ViewBag.SkillName = userSkill.SkillName;

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateUserSkillDto dto)
        {
            if (!ModelState.IsValid)
            {
                var existing = await _userSkillService.GetByIdAsync(
                    id, GetCurrentUserId());

                if (existing == null)
                    return NotFound();

                ViewBag.SkillName = existing.SkillName;
                return View(dto);
            }

            var result = await _userSkillService.UpdateAsync(
                id, GetCurrentUserId(), dto);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);

                var existing = await _userSkillService.GetByIdAsync(
                    id, GetCurrentUserId());

                if (existing == null)
                    return NotFound();

                ViewBag.SkillName = existing.SkillName;
                return View(dto);
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userSkillService.DeleteAsync(
                id, GetCurrentUserId());

            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"]
                = result.Message;

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadActiveSkillsAsync()
        {
            var skills = await _skillService.GetActiveAsync();

            ViewBag.Skills = new SelectList(
                skills,
                nameof(SkillDto.Id),
                nameof(SkillDto.Name));
        }
    }
}
