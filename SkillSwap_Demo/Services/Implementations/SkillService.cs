using SkillSwap_Demo.DTOs.Skill;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo.Services.Implementations
{
    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _repository;

        public SkillService(ISkillRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<SkillDto>> GetAllAsync()
        {
            var skills = await _repository.GetAllAsync();

            return skills.Select(MapToDto).ToList();
        }

        public async Task<List<SkillDto>> GetActiveAsync()
        {
            var skills = await _repository.GetActiveAsync();

            return skills.Select(MapToDto).ToList();
        }

        public async Task<SkillDto?> GetByIdAsync(int id)
        {
            var skill = await _repository.GetByIdAsync(id);

            return skill == null ? null : MapToDto(skill);
        }

        public async Task<(bool Success, string Message)> CreateAsync(
            CreateSkillDto dto)
        {
            string name = dto.Name.Trim();

            if (await _repository.ExistsByNameAsync(name))
            {
                return (false, "A skill with this name already exists.");
            }

            var skill = new Skill
            {
                Name = name,
                Description = dto.Description?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(skill);
            await _repository.SaveChangesAsync();

            return (true, "Skill created successfully.");
        }

        public async Task<(bool Success, string Message)> UpdateAsync(
            int id, UpdateSkillDto dto)
        {
            var skill = await _repository.GetByIdAsync(id);

            if (skill == null)
            {
                return (false, "Skill not found.");
            }

            string name = dto.Name.Trim();

            if (await _repository.ExistsByNameAsync(name, id))
            {
                return (false, "Another skill with this name already exists.");
            }

            skill.Name = name;
            skill.Description = dto.Description?.Trim();

            await _repository.UpdateAsync(skill);
            await _repository.SaveChangesAsync();

            return (true, "Skill updated successfully.");
        }

        public async Task<(bool Success, string Message)> DeactivateAsync(int id)
        {
            var skill = await _repository.GetByIdAsync(id);

            if (skill == null)
            {
                return (false, "Skill not found.");
            }

            if (!skill.IsActive)
            {
                return (false, "Skill is already inactive.");
            }

            skill.IsActive = false;

            await _repository.UpdateAsync(skill);
            await _repository.SaveChangesAsync();

            return (true, "Skill deactivated successfully.");
        }

        private static SkillDto MapToDto(Skill skill)
        {
            return new SkillDto
            {
                Id = skill.Id,
                Name = skill.Name,
                Description = skill.Description,
                IsActive = skill.IsActive,
                CreatedAt = skill.CreatedAt
            };
        }

        public async Task<(bool Success, string Message)> ActivateAsync(int id)
        {
            var skill = await _repository.GetByIdAsync(id);

            if (skill == null)
            {
                return (false, "Skill not found.");
            }

            if (skill.IsActive)
            {
                return (false, "This skill is already active.");
            }

            skill.IsActive = true;

            await _repository.UpdateAsync(skill);
            await _repository.SaveChangesAsync();

            return (true, "Skill activated successfully.");
        }
    }
}
