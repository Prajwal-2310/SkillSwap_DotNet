using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.DTOs.Skill;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]
    public class SkillsController : Controller
    {
        private readonly ISkillService _skillService;

        public SkillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        // GET: /Skills
        public async Task<IActionResult> Index()
        {
            var skills = await _skillService.GetAllAsync();
            return View(skills);
        }

        // GET: /Skills/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Skills/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSkillDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var result = await _skillService.CreateAsync(dto);

            if (!result.Success)
            {
                ModelState.AddModelError(nameof(dto.Name), result.Message);
                return View(dto);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Skills/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var skill = await _skillService.GetByIdAsync(id);

            if (skill == null)
                return NotFound();

            var dto = new UpdateSkillDto
            {
                Name = skill.Name,
                Description = skill.Description
            };

            ViewBag.SkillId = id;

            return View(dto);
        }

        // POST: /Skills/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSkillDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SkillId = id;
                return View(dto);
            }

            var result = await _skillService.UpdateAsync(id, dto);

            if (!result.Success)
            {
                if (result.Message == "Skill not found.")
                    return NotFound();

                ModelState.AddModelError(nameof(dto.Name), result.Message);
                ViewBag.SkillId = id;
                return View(dto);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        // POST: /Skills/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _skillService.DeactivateAsync(id);

            if (!result.Success)
                TempData["Error"] = result.Message;
            else
                TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var skill = await _skillService.GetByIdAsync(id);

            if (skill == null)
            {
                return NotFound();
            }

            return View(skill);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _skillService.ActivateAsync(id);

            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"]
                = result.Message;

            return RedirectToAction(nameof(Index));
        }
    }
}
