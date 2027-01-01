
using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface IFeedbackRepository
    {
        // Adds new feedback to the database.
        Task AddAsync(Feedback feedback);

        // Retrieves feedback using its unique ID.
        Task<Feedback?> GetByIdAsync(int id);

        // Checks whether feedback already exists for a reviewer,
        // reviewee, skill and learning session.
        Task<bool> ExistsAsync(
            string reviewerId,
            string revieweeId,
            int skillId,
            int learningSessionId);

        // Retrieves all feedback received by a particular user.
        Task<List<Feedback>> GetByRevieweeIdAsync(string revieweeId);

        // Retrieves all feedback submitted by a particular user.
        Task<List<Feedback>> GetByReviewerIdAsync(string reviewerId);

        // Updates an existing feedback record.
        Task UpdateAsync(Feedback feedback);

        // Retrieves all feedback records.
        // Primarily useful for admin moderation.
        Task<List<Feedback>> GetAllAsync();
    }
}
