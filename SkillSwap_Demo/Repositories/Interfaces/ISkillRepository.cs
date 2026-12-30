using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface ISkillRepository
    {
        Task<List<Skill>> GetAllAsync();

        Task<List<Skill>> GetActiveAsync();

        Task<Skill?> GetByIdAsync(int id);

        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);

        Task<bool> IsActiveAsync(int id);

        Task AddAsync(Skill skill);

        Task UpdateAsync(Skill skill);

        Task SaveChangesAsync();
    }
}