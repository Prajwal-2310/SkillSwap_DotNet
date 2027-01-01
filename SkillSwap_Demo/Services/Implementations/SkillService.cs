using Microsoft.AspNetCore.Http.HttpResults;
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Implementations;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using System.Security.Claims;

namespace SkillSwap_Demo.Services.Implementations
{
    public class SkillService : ISkillService
    {
        private readonly ISkillRepository _skillRepository;
        
        public SkillService(ISkillRepository skillRepository)
        {
            _skillRepository = skillRepository;
            
        }

    //Create a new Skill
        public async Task<ServiceResult> CreateSkillAsync(Skill skill)
        {
            //Check Withespace or empty it is
            if (string.IsNullOrWhiteSpace(skill.Name))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Skill name is required."
                };
            }

            skill.Name = skill.Name.Trim();

            //Check the skill is already present or not
            if(await _skillRepository.ExistsByNameAsync(skill.Name))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Skill is Already Present"
                };
            }

            //Add the skill
            await _skillRepository.AddAsync(skill);

            return new ServiceResult
            {
                Success = true,
                Message = "Skill Added Successfully"
            };
        }

    //Get All the active Skills
        public async Task<List<Skill>> GetActiveSkillsAsync()
        {
            return await _skillRepository.GetActiveSkillsAsync();
        }

    //Get all skills
        public async Task<List<Skill>> GetAllSkillsAsync()
        {
            return await _skillRepository.GetAllAsync();
        }

    //Get skill by id
        public async Task<Skill?> GetSkillByIdAsync(int id)
        {
            return await _skillRepository.GetByIdAsync(id);
            
        }

    //Change the status
        public async Task<ServiceResult> ToggleSkillStatusAsync(int id)
        {
            //Get the skill
            var existingSkill = await _skillRepository.GetByIdAsync(id);
            
            //Check skill exist or not
            if (existingSkill == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Skill not Exist!!!."
                };
            }

            //Chane the activeness
            existingSkill.IsActive = !existingSkill.IsActive;

            await _skillRepository.UpdateAsync(existingSkill);

            return new ServiceResult
            {
                Success = true,
                Message = existingSkill.IsActive
                     ? "Skill activated successfully."
                     : "Skill deactivated successfully."
            };
        }

    //Update skill
        public async Task<ServiceResult> UpdateSkillAsync(int id, Skill skill)
        {
            //Chcek skill section is not empty
            if (string.IsNullOrWhiteSpace(skill.Name))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Skill name is required."
                };
            }

            skill.Name = skill.Name.Trim();
            
            //Find the existing skill
            var existingSkill = await _skillRepository.GetByIdAsync(id);

            if(existingSkill == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Skill not exist!!!."
                };
            }

            //Chcek Duplicate
            if(await _skillRepository.ExistsByNameAsync(skill.Name, id))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Skill Already Exist!!!."
                };
            }

            //Update the skill and discription
            existingSkill.Name = skill.Name;
            existingSkill.Description = skill.Description;
            await _skillRepository.UpdateAsync(existingSkill);

            return new ServiceResult
            {
                Success = true,
                Message = "Skill Updation Done Successfully"
            };
        }
    }
}
