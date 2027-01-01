
using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface ILearningSessionRepository
    {
        //Save a Learning Session
        Task AddAsync(LearningSession session);

        //Get the learning session by Id
        Task<LearningSession?> GetByIdAsync(int id);

        //Get the learning session by user id
        Task<List<LearningSession>> GetByUserIdAsync(string userId);

        //Update the session
        Task UpdateAsync(LearningSession session);

        //Get the session by exchange request id
        Task<List<LearningSession>> GetByExchangeRequestIdAsync(int exchangeRequestId);
    }
}
