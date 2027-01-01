using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface ISkillRepository
    {
        //Get All Skills
        Task<List<Skill>> GetAllAsync();

        //Retrieve one skill by id
        Task<Skill?> GetByIdAsync(int id);

        //Retrive only Active skill
        Task<List<Skill>> GetActiveSkillsAsync();

        //Check the skill is alredy exist or not
        Task<bool> ExistsByNameAsync(string name);

        //Check name exist on other skill
        Task<bool> ExistsByNameAsync(string name, int excludeSkillId);

        //Add a new skill
        Task AddAsync(Skill skill);
        
        //Update a Skill
        Task UpdateAsync(Skill skill);
    }
}
