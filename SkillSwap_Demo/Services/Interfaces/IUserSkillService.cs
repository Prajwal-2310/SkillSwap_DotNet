using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IUserSkillService
    {
        //Get the current user skill
        Task<List<UserSkill>> GetMySkillsAsync();

        //Add a teaching or learning skill
        Task<ServiceResult> AddSkillAsync(UserSkill skill);

        //Update the User skill
        Task<ServiceResult> UpdateSkillAsync(int id, UserSkill skill);

        //Delete user skill
        Task<ServiceResult> DeleteSkillAsync(int id);

        //Get the skill by id
        Task<UserSkill?> GetSkillByIdAsync(int id);
    }
}
