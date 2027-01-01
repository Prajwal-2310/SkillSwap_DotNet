
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Implementations
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository _feedbackRepository;
        private readonly ILearningSessionRepository _learningSessionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // Inject repositories and HttpContextAccessor.
        public FeedbackService(
            IFeedbackRepository feedbackRepository,
            ILearningSessionRepository learningSessionRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _feedbackRepository = feedbackRepository;
            _learningSessionRepository = learningSessionRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        // Gets the currently authenticated user's ID.
        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User?
                .FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Submits feedback for a completed learning session.
        public async Task<ServiceResult> SubmitFeedbackAsync(
            CreateFeedbackViewModel model)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };
            }

            // Retrieve the learning session.
            var session = await _learningSessionRepository
                .GetByIdAsync(model.LearningSessionId);

            if (session == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Learning session not found."
                };
            }

            // Feedback can only be submitted after session completion.
            if (session.Status != LearningSessionStatus.COMPLETED)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Feedback can only be submitted for completed sessions."
                };
            }

            // Only the sender or receiver can submit feedback.
            if (session.ExchangeRequest.SenderId != userId &&
                session.ExchangeRequest.ReceiverId != userId)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You are not authorized to submit feedback for this session."
                };
            }

            // Automatically identify the reviewee.
            string revieweeId =
                session.ExchangeRequest.SenderId == userId
                    ? session.ExchangeRequest.ReceiverId
                    : session.ExchangeRequest.SenderId;

            // Validate that the selected skill belongs to this exchange.
            bool validSkill =
                session.ExchangeRequest.OfferedSkillId == model.SkillId ||
                session.ExchangeRequest.RequestedSkillId == model.SkillId;

            if (!validSkill)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "The selected skill is not associated with this exchange."
                };
            }

            // Validate rating.
            if (model.Rating < 1 || model.Rating > 5)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Rating must be between 1 and 5."
                };
            }

            // Validate comments.
            if (string.IsNullOrWhiteSpace(model.Comments) ||
                model.Comments.Trim().Length < 10 ||
                model.Comments.Trim().Length > 500)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Comments must be between 10 and 500 characters."
                };
            }

            // Prevent duplicate feedback for the same session and skill.
            bool alreadyExists = await _feedbackRepository.ExistsAsync(
                userId,
                revieweeId,
                model.SkillId,
                model.LearningSessionId);

            if (alreadyExists)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You have already submitted feedback for this skill and session."
                };
            }

            // Create the feedback record.
            var feedback = new Feedback
            {
                ReviewerId = userId,
                RevieweeId = revieweeId,
                ExchangeRequestId = session.ExchangeRequestId,
                LearningSessionId = session.Id,
                SkillId = model.SkillId,
                Rating = model.Rating,
                Comments = model.Comments.Trim(),

                // Feedback requires admin approval before publication.
                Status = FeedbackStatus.PENDING,

                CreatedAt = DateTime.UtcNow
            };

            await _feedbackRepository.AddAsync(feedback);

            return new ServiceResult
            {
                Success = true,
                Message = "Feedback submitted successfully. It is waiting for admin approval."
            };
        }

        // Retrieves approved feedback received by a particular user.
        public async Task<List<FeedbackViewModel>> GetReceivedFeedbackAsync(
            string revieweeId)
        {
            var feedbacks = await _feedbackRepository
                .GetByRevieweeIdAsync(revieweeId);

            return feedbacks.Select(ConvertToViewModel).ToList();
        }

        // Retrieves all feedback submitted by the logged-in user.
        public async Task<List<FeedbackViewModel>> GetMyFeedbackAsync()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return new List<FeedbackViewModel>();

            var feedbacks = await _feedbackRepository
                .GetByReviewerIdAsync(userId);

            return feedbacks.Select(ConvertToViewModel).ToList();
        }

        // Retrieves a particular feedback record.
        public async Task<FeedbackViewModel?> GetFeedbackByIdAsync(int id)
        {
            var feedback = await _feedbackRepository.GetByIdAsync(id);

            if (feedback == null)
                return null;

            return ConvertToViewModel(feedback);
        }

        // Retrieves all feedback records for admin moderation.
        public async Task<List<FeedbackViewModel>> GetAllFeedbackAsync()
        {
            var feedbacks = await _feedbackRepository.GetAllAsync();

            return feedbacks.Select(ConvertToViewModel).ToList();
        }

        // Admin approves or rejects pending feedback.
        public async Task<ServiceResult> ModerateFeedbackAsync(
            int feedbackId,
            FeedbackModerationViewModel model)
        {
            // Retrieve the feedback record.
            var feedback = await _feedbackRepository.GetByIdAsync(feedbackId);

            if (feedback == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Feedback not found."
                };
            }

            // Only pending feedback can be moderated.
            if (feedback.Status != FeedbackStatus.PENDING)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "This feedback has already been moderated."
                };
            }

            // Only APPROVED or REJECTED statuses are allowed.
            if (model.Status != FeedbackStatus.APPROVED &&
                model.Status != FeedbackStatus.REJECTED)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Please select a valid moderation status."
                };
            }

            // Update feedback status.
            feedback.Status = model.Status;

            await _feedbackRepository.UpdateAsync(feedback);

            return new ServiceResult
            {
                Success = true,
                Message = model.Status == FeedbackStatus.APPROVED
                    ? "Feedback approved successfully."
                    : "Feedback rejected successfully."
            };
        }

        // Converts Feedback entity into FeedbackViewModel.
        private static FeedbackViewModel ConvertToViewModel(Feedback feedback)
        {
            return new FeedbackViewModel
            {
                Id = feedback.Id,

                ReviewerId = feedback.ReviewerId,
                ReviewerName = feedback.Reviewer.FullName,

                RevieweeId = feedback.RevieweeId,
                RevieweeName = feedback.Reviewee.FullName,

                LearningSessionId = feedback.LearningSessionId,
                SessionTitle = feedback.LearningSession.Title,

                SkillId = feedback.SkillId,
                SkillName = feedback.Skill.Name,

                Rating = feedback.Rating,
                Comments = feedback.Comments,
                Status = feedback.Status,
                CreatedAt = feedback.CreatedAt
            };
        }
    }
}
