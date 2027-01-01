using Microsoft.AspNetCore.Identity;
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface ISkillService
    {
        //Get All skills
        Task<List<Skill>> GetAllSkillsAsync();

        //Get Active Skill
        Task<List<Skill>> GetActiveSkillsAsync();

        //Get Skill by Id
        Task<Skill?> GetSkillByIdAsync(int id);

        //Validate and create skill
        Task<ServiceResult?> CreateSkillAsync(Skill skill);

        //Validate and update skill
        Task<ServiceResult?> UpdateSkillAsync(int id, Skill skill);

        //Activate Deactivate the skill
        Task<ServiceResult> ToggleSkillStatusAsync(int id);
    }
}
