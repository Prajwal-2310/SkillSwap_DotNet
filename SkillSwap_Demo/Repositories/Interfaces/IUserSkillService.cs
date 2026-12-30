using SkillSwap_Demo.DTOs.Skill;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IUserSkillService
    {
        Task<List<UserSkillDto>> GetMySkillsAsync(string userId);

        Task<UserSkillDto?> GetByIdAsync(int id, string userId);

        Task<(bool Success, string Message)> AddAsync(
            string userId, AddUserSkillDto dto);

        Task<(bool Success, string Message)> UpdateAsync(
            int id, string userId, UpdateUserSkillDto dto);

        Task<(bool Success, string Message)> DeleteAsync(
            int id, string userId);
    }
}