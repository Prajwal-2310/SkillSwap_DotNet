
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface ILearningSessionService
    {
        // Creates a learning session for an accepted exchange request.
        Task<ServiceResult> CreateSessionAsync(CreateLearningSessionViewModel model);

        // Retrieves all learning sessions involving the currently logged-in user.
        Task<List<LearningSessionViewModel>> GetMySessionsAsync();

        // Retrieves details of a particular learning session.
        Task<LearningSessionViewModel?> GetSessionByIdAsync(int id);

        // Updates an existing scheduled learning session.
        Task<ServiceResult> UpdateSessionAsync(int id, EditLearningSessionViewModel model);

        // Allows a participant to confirm completion of a learning session.
        Task<ServiceResult> ConfirmCompletionAsync(int sessionId);

        // Cancels a scheduled learning session.
        Task<ServiceResult> CancelSessionAsync(int sessionId);
    }
}
