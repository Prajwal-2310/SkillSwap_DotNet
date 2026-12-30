using SkillSwap_Demo.DTOs.Skill;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo.Services.Implementations
{
    public class UserSkillService : IUserSkillService
    {
        private readonly IUserSkillRepository _userSkillRepository;
        private readonly ISkillRepository _skillRepository;

        public UserSkillService(
            IUserSkillRepository userSkillRepository,
            ISkillRepository skillRepository)
        {
            _userSkillRepository = userSkillRepository;
            _skillRepository = skillRepository;
        }

        public async Task<List<UserSkillDto>> GetMySkillsAsync(string userId)
        {
            var userSkills =
                await _userSkillRepository.GetByUserIdAsync(userId);

            return userSkills.Select(MapToDto).ToList();
        }

        public async Task<UserSkillDto?> GetByIdAsync(int id, string userId)
        {
            var userSkill =
                await _userSkillRepository.GetByIdAsync(id, userId);

            return userSkill == null ? null : MapToDto(userSkill);
        }

        public async Task<(bool Success, string Message)> AddAsync(
            string userId, AddUserSkillDto dto)
        {   
            if (!await _skillRepository.IsActiveAsync(dto.SkillId))
            {
                return (false, "Selected skill does not exist or is inactive.");
            }

            if (await _userSkillRepository.ExistsAsync(
                userId, dto.SkillId, dto.SkillType))
            {
                return (false, "You have already added this skill with the selected type.");
            }

            var userSkill = new UserSkill
            {
                UserId = userId,
                SkillId = dto.SkillId,
                SkillType = dto.SkillType,
                ProficiencyLevel = dto.ProficiencyLevel,
                Description = dto.Description?.Trim()
            };

            await _userSkillRepository.AddAsync(userSkill);
            await _userSkillRepository.SaveChangesAsync();

            return (true, "Skill added to your profile successfully.");
        }

        public async Task<(bool Success, string Message)> UpdateAsync(
            int id, string userId, UpdateUserSkillDto dto)
        {
            var userSkill =
                await _userSkillRepository.GetByIdAsync(id, userId);

            if (userSkill == null)
            {
                return (false, "Skill listing not found.");
            }
            
            if (await _userSkillRepository.ExistsAsync(
                userId, userSkill.SkillId, dto.SkillType, id))
            {
                return (false, "You already have this skill listed with the selected type.");
            }

            userSkill.SkillType = dto.SkillType;
            userSkill.ProficiencyLevel = dto.ProficiencyLevel;
            userSkill.Description = dto.Description?.Trim();

            await _userSkillRepository.SaveChangesAsync();

            return (true, "Your skill listing was updated successfully.");
        }

        public async Task<(bool Success, string Message)> DeleteAsync(
            int id, string userId)
        {
            var userSkill =
                await _userSkillRepository.GetByIdAsync(id, userId);

            if (userSkill == null)
            {
                return (false, "Skill listing not found.");
            }

            await _userSkillRepository.DeleteAsync(userSkill);
            await _userSkillRepository.SaveChangesAsync();

            return (true, "Skill removed from your profile.");
        }

        private static UserSkillDto MapToDto(UserSkill userSkill)
        {
            return new UserSkillDto
            {
                Id = userSkill.Id,
                SkillId = userSkill.SkillId,
                SkillName = userSkill.Skill.Name,
                SkillType = userSkill.SkillType,
                ProficiencyLevel = userSkill.ProficiencyLevel,
                Description = userSkill.Description
            };
        }
    }
}