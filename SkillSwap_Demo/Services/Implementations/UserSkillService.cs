
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using System.Security.Claims;

namespace SkillSwap_Demo.Services.Implementations
{
    public class UserSkillService : IUserSkillService
    {
        private readonly ISkillRepository _skillRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserSkillRepository _userSkillRepository;

        public UserSkillService(
            ISkillRepository skillRepository,
            IHttpContextAccessor httpContextAccessor,
            IUserSkillRepository userSkillRepository)
        {
            _skillRepository = skillRepository;
            _httpContextAccessor = httpContextAccessor;
            _userSkillRepository = userSkillRepository;
        }

        // Add a new User Skill record
        public async Task<ServiceResult> AddSkillAsync(UserSkill skill)
        {
            // Step 1: Validate input
            if (skill == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Invalid skill information."
                };
            }

            // Step 2: Find authenticated user ID
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };
            }

            // Step 3: Validate SkillId
            if (skill.SkillId <= 0)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Please select a valid skill."
                };
            }

            // Step 4: Validate selected skill
            var existingSkill = await _skillRepository.GetByIdAsync(skill.SkillId);

            if (existingSkill == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Skill not found."
                };
            }

            // Step 5: Check whether skill is active
            if (!existingSkill.IsActive)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Selected skill is inactive."
                };
            }

            // Step 6: Validate SkillType
            if (!Enum.IsDefined(typeof(SkillType), skill.SkillType))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Invalid skill type selected."
                };
            }

            // Step 7: Validate ProficiencyLevel
            if (!Enum.IsDefined(typeof(ProficiencyLevel), skill.ProficiencyLevel))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Invalid proficiency level selected."
                };
            }

            // Step 8: Check duplicate skill
            var isDuplicate = await _userSkillRepository.ExistsAsync(
                userId, skill.SkillId, skill.SkillType);

            if (isDuplicate)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You have already added this skill with the selected type."
                };
            }

            // Step 9: Assign authenticated UserId
            skill.UserId = userId;

            // Step 10: Save UserSkill
            await _userSkillRepository.AddAsync(skill);

            return new ServiceResult
            {
                Success = true,
                Message = "Skill added successfully."
            };
        }

        // Get current user's skills
        public async Task<List<UserSkill>> GetMySkillsAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new List<UserSkill>();
            }

            return await _userSkillRepository.GetByUserIdAsync(userId);
        }

        // Update an existing UserSkill
        public async Task<ServiceResult> UpdateSkillAsync(int id, UserSkill skill)
        {
            // Step 1: Validate input
            if (skill == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Invalid skill information."
                };
            }

            // Step 2: Get authenticated UserId
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };
            }

            // Step 3: Get existing UserSkill record
            var existingUserSkill = await _userSkillRepository.GetByIdAsync(id);

            if (existingUserSkill == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User skill record not found."
                };
            }

            // Step 4: Check ownership
            if (existingUserSkill.UserId != userId)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You are not authorized to update this skill."
                };
            }

            // Step 5: Validate ProficiencyLevel
            if (!Enum.IsDefined(typeof(ProficiencyLevel), skill.ProficiencyLevel))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Invalid proficiency level selected."
                };
            }

            // Step 6: Validate Description
            if (skill.Description?.Length > 250)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Description cannot exceed 250 characters."
                };
            }

            // Step 7: Update permitted fields only
            existingUserSkill.ProficiencyLevel = skill.ProficiencyLevel;
            existingUserSkill.Description = skill.Description?.Trim();

            // Step 8: Save changes
            await _userSkillRepository.UpdateAsync(existingUserSkill);

            return new ServiceResult
            {
                Success = true,
                Message = "User skill updated successfully."
            };
        }

        // Delete a UserSkill
        public async Task<ServiceResult> DeleteSkillAsync(int id)
        {
            // Step 1: Get authenticated UserId
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };
            }

            // Step 2: Get existing UserSkill record
            var existingUserSkill = await _userSkillRepository.GetByIdAsync(id);

            if (existingUserSkill == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User skill record not found."
                };
            }

            // Step 3: Check ownership
            if (existingUserSkill.UserId != userId)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You are not authorized to delete this skill."
                };
            }

            // Step 4: Delete UserSkill
            await _userSkillRepository.DeleteAsync(id);

            return new ServiceResult
            {
                Success = true,
                Message = "User skill deleted successfully."
            };
        }


        public async Task<UserSkill?> GetSkillByIdAsync(int id)
        {
            // Step 1: Get authenticated UserId
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            // Step 2: Fetch UserSkill record
            var existingUserSkill = await _userSkillRepository.GetByIdAsync(id);

            if (existingUserSkill == null)
            {
                return null;
            }

            // Step 3: Verify ownership
            if (existingUserSkill.UserId != userId)
            {
                return null;
            }

            // Step 4: Return the record
            return existingUserSkill;
        }

    }
}
