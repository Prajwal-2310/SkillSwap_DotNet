
using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface IUserReportRepository
    {
        // Adds a new report to the database.
        Task AddAsync(UserReport report);

        // Retrieves a report by its unique ID.
        Task<UserReport?> GetByIdAsync(int id);

        // Retrieves all reports submitted by a particular user.
        Task<List<UserReport>> GetByReporterIdAsync(string reporterId);

        // Retrieves all reports for admin moderation.
        Task<List<UserReport>> GetAllAsync();

        // Checks whether a user has already reported specific feedback.
        Task<bool> ExistsAsync(int feedbackId, string reportedByUserId);

        // Updates an existing report after admin moderation.
        Task UpdateAsync(UserReport report);
    }
}
