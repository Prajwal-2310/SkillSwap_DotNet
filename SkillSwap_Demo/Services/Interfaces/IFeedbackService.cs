
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IFeedbackService
    {
        // Submit feedback after completing a learning session.
        Task<ServiceResult> SubmitFeedbackAsync(
            CreateFeedbackViewModel model);

        // Retrieve approved feedback received by a user.
        Task<List<FeedbackViewModel>> GetReceivedFeedbackAsync(
            string revieweeId);

        // Retrieve feedback submitted by the logged-in user.
        Task<List<FeedbackViewModel>> GetMyFeedbackAsync();

        // Retrieve feedback details using its ID.
        Task<FeedbackViewModel?> GetFeedbackByIdAsync(int id);

        // Retrieve all feedback records for Admin.
        Task<List<FeedbackViewModel>> GetAllFeedbackAsync();

        // Admin approves or rejects submitted feedback.
        Task<ServiceResult> ModerateFeedbackAsync(
            int feedbackId,
            FeedbackModerationViewModel model);
    }
}
