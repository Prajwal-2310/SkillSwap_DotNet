using SkillSwap_Demo.DTOs.Skill;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface ISkillService
    {
        Task<List<SkillDto>> GetAllAsync();

        Task<List<SkillDto>> GetActiveAsync();

        Task<SkillDto?> GetByIdAsync(int id);

        Task<(bool Success, string Message)> CreateAsync(CreateSkillDto dto);

        Task<(bool Success, string Message)> UpdateAsync(
            int id, UpdateSkillDto dto);

        Task<(bool Success, string Message)> DeactivateAsync(int id);

        Task<(bool Success, string Message)> ActivateAsync(int id);
    }
}
