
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
    public class LearningSessionService : ILearningSessionService
    {
        private readonly ILearningSessionRepository _learningSessionRepository;
        private readonly IExchangeRequestRepository _exchangeRequestRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // Inject required repositories and HttpContextAccessor.
        public LearningSessionService(
            ILearningSessionRepository learningSessionRepository,
            IExchangeRequestRepository exchangeRequestRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _learningSessionRepository = learningSessionRepository;
            _exchangeRequestRepository = exchangeRequestRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        // Gets the ID of the currently authenticated user.
        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User?
                .FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Creates a new learning session for an accepted exchange request.
        public async Task<ServiceResult> CreateSessionAsync(
            CreateLearningSessionViewModel model)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };

            // Retrieve the associated exchange request.
            var request = await _exchangeRequestRepository
                .GetByIdAsync(model.ExchangeRequestId);

            if (request == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Exchange request not found."
                };

            // Only participants of the exchange request can create a session.
            if (request.SenderId != userId && request.ReceiverId != userId)
                return new ServiceResult
                {
                    Success = false,
                    Message = "You are not authorized to create this session."
                };

            // Sessions can only be created for accepted exchange requests.
            if (request.Status != ExchangeRequestStatus.ACCEPTED)
                return new ServiceResult
                {
                    Success = false,
                    Message = "A session can only be created for an accepted exchange request."
                };

            // Prevent scheduling sessions in the past.
            if (model.ScheduledDate <= DateTime.Now)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Session date and time must be in the future."
                };

            // Validate the session duration.
            if (model.Duration < 15 || model.Duration > 240)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Duration must be between 15 and 240 minutes."
                };

            // Validate the selected learning mode.
            if (!Enum.IsDefined(typeof(LearningMode), model.LearningMode))
                return new ServiceResult
                {
                    Success = false,
                    Message = "Invalid learning mode selected."
                };

            // Create the learning session.
            var session = new LearningSession
            {
                ExchangeRequestId = model.ExchangeRequestId,
                CreatedByUserId = userId,
                Title = model.Title.Trim(),
                ScheduledDate = model.ScheduledDate,
                Duration = model.Duration,
                LearningMode = model.LearningMode,
                Notes = string.IsNullOrWhiteSpace(model.Notes)
                    ? null
                    : model.Notes.Trim(),
                Status = LearningSessionStatus.SCHEDULED,
                SenderConfirmed = false,
                ReceiverConfirmed = false
            };

            await _learningSessionRepository.AddAsync(session);

            return new ServiceResult
            {
                Success = true,
                Message = "Learning session created successfully."
            };
        }

        // Retrieves all sessions involving the currently logged-in user.
        public async Task<List<LearningSessionViewModel>> GetMySessionsAsync()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return new List<LearningSessionViewModel>();

            var sessions = await _learningSessionRepository
                .GetByUserIdAsync(userId);

            return sessions.Select(ConvertToViewModel).ToList();
        }

        // Retrieves a particular session only if the current user is a participant.
        public async Task<LearningSessionViewModel?> GetSessionByIdAsync(int id)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return null;

            var session = await _learningSessionRepository.GetByIdAsync(id);

            if (session == null)
                return null;

            // Verify that the current user is a participant.
            if (session.ExchangeRequest.SenderId != userId &&
                session.ExchangeRequest.ReceiverId != userId)
                return null;

            return ConvertToViewModel(session);
        }

        // Updates an existing scheduled session.
        public async Task<ServiceResult> UpdateSessionAsync(
            int id,
            EditLearningSessionViewModel model)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };

            var session = await _learningSessionRepository.GetByIdAsync(id);

            if (session == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Learning session not found."
                };

            // Only the participants can update the session.
            if (session.ExchangeRequest.SenderId != userId &&
                session.ExchangeRequest.ReceiverId != userId)
                return new ServiceResult
                {
                    Success = false,
                    Message = "You are not authorized to update this session."
                };

            // Only scheduled sessions can be edited.
            if (session.Status != LearningSessionStatus.SCHEDULED)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only scheduled sessions can be updated."
                };

            if (model.ScheduledDate <= DateTime.Now)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Session date and time must be in the future."
                };

            if (model.Duration < 15 || model.Duration > 240)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Duration must be between 15 and 240 minutes."
                };

            if (!Enum.IsDefined(typeof(LearningMode), model.LearningMode))
                return new ServiceResult
                {
                    Success = false,
                    Message = "Invalid learning mode selected."
                };

            // Update only the fields that users are allowed to edit.
            session.Title = model.Title.Trim();
            session.ScheduledDate = model.ScheduledDate;
            session.Duration = model.Duration;
            session.LearningMode = model.LearningMode;
            session.Notes = string.IsNullOrWhiteSpace(model.Notes)
                ? null
                : model.Notes.Trim();

            // Reset confirmations because the session details have changed.
            session.SenderConfirmed = false;
            session.ReceiverConfirmed = false;

            await _learningSessionRepository.UpdateAsync(session);

            return new ServiceResult
            {
                Success = true,
                Message = "Learning session updated successfully."
            };
        }

        // Allows a participant to confirm that the learning session is completed.
        public async Task<ServiceResult> ConfirmCompletionAsync(int sessionId)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };

            var session = await _learningSessionRepository.GetByIdAsync(sessionId);

            if (session == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Learning session not found."
                };

            // Only the sender and receiver can confirm completion.
            if (session.ExchangeRequest.SenderId != userId &&
                session.ExchangeRequest.ReceiverId != userId)
                return new ServiceResult
                {
                    Success = false,
                    Message = "You are not authorized to confirm this session."
                };

            if (session.Status != LearningSessionStatus.SCHEDULED)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only scheduled sessions can be confirmed."
                };

            // Record confirmation for the appropriate participant.
            if (session.ExchangeRequest.SenderId == userId)
            {
                if (session.SenderConfirmed)
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "You have already confirmed this session."
                    };

                session.SenderConfirmed = true;
            }
            else
            {
                if (session.ReceiverConfirmed)
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "You have already confirmed this session."
                    };

                session.ReceiverConfirmed = true;
            }

            // Mark the session completed only after both participants confirm.
            if (session.SenderConfirmed && session.ReceiverConfirmed)
            {
                session.Status = LearningSessionStatus.COMPLETED;
            }

            await _learningSessionRepository.UpdateAsync(session);

            return new ServiceResult
            {
                Success = true,
                Message = session.Status == LearningSessionStatus.COMPLETED
                    ? "Both participants confirmed. Session completed successfully."
                    : "Your confirmation has been recorded. Waiting for the other participant."
            };
        }

        // Cancels a scheduled learning session.
        public async Task<ServiceResult> CancelSessionAsync(int sessionId)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return new ServiceResult
                {
                    Success = false,
                    Message = "User authentication required."
                };

            var session = await _learningSessionRepository.GetByIdAsync(sessionId);

            if (session == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Learning session not found."
                };

            // Only participants can cancel the session.
            if (session.ExchangeRequest.SenderId != userId &&
                session.ExchangeRequest.ReceiverId != userId)
                return new ServiceResult
                {
                    Success = false,
                    Message = "You are not authorized to cancel this session."
                };

            // Completed or already cancelled sessions cannot be cancelled again.
            if (session.Status != LearningSessionStatus.SCHEDULED)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only scheduled sessions can be cancelled."
                };

            session.Status = LearningSessionStatus.CANCELLED;

            await _learningSessionRepository.UpdateAsync(session);

            return new ServiceResult
            {
                Success = true,
                Message = "Learning session cancelled successfully."
            };
        }

        // Converts the LearningSession entity into a ViewModel.
        // This keeps database entities separate from the presentation layer.
        private static LearningSessionViewModel ConvertToViewModel(
            LearningSession session)
        {
            return new LearningSessionViewModel
            {
                Id = session.Id,
                ExchangeRequestId = session.ExchangeRequestId,
                Title = session.Title,
                ScheduledDate = session.ScheduledDate,
                Duration = session.Duration,
                LearningMode = session.LearningMode,
                Notes = session.Notes,
                Status = session.Status,
                SenderConfirmed = session.SenderConfirmed,
                ReceiverConfirmed = session.ReceiverConfirmed,

                CreatedByUserId = session.CreatedByUserId,
                CreatedByUserName = session.CreatedByUser.FullName,

                SenderId = session.ExchangeRequest.SenderId,
                SenderName = session.ExchangeRequest.Sender.FullName,

                ReceiverId = session.ExchangeRequest.ReceiverId,
                ReceiverName = session.ExchangeRequest.Receiver.FullName
            };
        }
    }
}
