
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
    public class UserReportService : IUserReportService
    {
        private readonly IUserReportRepository _reportRepository;
        private readonly IFeedbackRepository _feedbackRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserReportService(
            IUserReportRepository reportRepository,
            IFeedbackRepository feedbackRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _reportRepository = reportRepository;
            _feedbackRepository = feedbackRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        // Gets the ID of the currently logged-in user.
        private string? GetCurrentUserId()
        {
            return _httpContextAccessor.HttpContext?
                .User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Submits a report against feedback.
        public async Task<ServiceResult> SubmitReportAsync(
            CreateUserReportViewModel model)
        {
            string? userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return new ServiceResult
                {
                    Success = false,
                    Message = "Please log in to submit a report."
                };

            var feedback = await _feedbackRepository.GetByIdAsync(model.FeedbackId);

            if (feedback == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Feedback not found."
                };

            // Users cannot report their own submitted feedback.
            if (feedback.ReviewerId == userId)
                return new ServiceResult
                {
                    Success = false,
                    Message = "You cannot report your own feedback."
                };

            // Only approved feedback is publicly visible and reportable.
            if (feedback.Status != FeedbackStatus.APPROVED)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Only approved feedback can be reported."
                };

            // Prevent the same user from reporting the same feedback more than once.
            bool alreadyReported = await _reportRepository.ExistsAsync(
                model.FeedbackId, userId);

            if (alreadyReported)
                return new ServiceResult
                {
                    Success = false,
                    Message = "You have already reported this feedback."
                };

            string reason = model.Reason?.Trim() ?? string.Empty;

            if (reason.Length < 10 || reason.Length > 500)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Report reason must be between 10 and 500 characters."
                };

            var report = new UserReport
            {
                FeedbackId = model.FeedbackId,
                ReportedByUserId = userId,
                Reason = reason,
                Status = ReportStatus.PENDING,
                CreatedAt = DateTime.UtcNow
            };

            await _reportRepository.AddAsync(report);

            return new ServiceResult
            {
                Success = true,
                Message = "Feedback reported successfully. Admin will review it."
            };
        }

        // Retrieves reports submitted by the currently logged-in user.
        public async Task<List<UserReportViewModel>> GetMyReportsAsync()
        {
            string? userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return new List<UserReportViewModel>();

            var reports = await _reportRepository.GetByReporterIdAsync(userId);

            return reports.Select(MapToViewModel).ToList();
        }

        // Retrieves a particular report by ID.
        public async Task<UserReportViewModel?> GetReportByIdAsync(int id)
        {
            var report = await _reportRepository.GetByIdAsync(id);

            if (report == null)
                return null;

            return MapToViewModel(report);
        }

        // Retrieves all reports for admin moderation.
        public async Task<List<UserReportViewModel>> GetAllReportsAsync()
        {
            var reports = await _reportRepository.GetAllAsync();

            return reports.Select(MapToViewModel).ToList();
        }

        // Updates report status after admin moderation.
        public async Task<ServiceResult> UpdateReportStatusAsync(
            int reportId,
            ReportStatusUpdateViewModel model)
        {
            var report = await _reportRepository.GetByIdAsync(reportId);

            if (report == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Report not found."
                };

            // Only valid final moderation statuses should be accepted.
            if (model.Status == ReportStatus.PENDING ||
                !Enum.IsDefined(typeof(ReportStatus), model.Status))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Please select a valid moderation status."
                };
            }

            string resolutionNote = model.ResolutionNote?.Trim() ?? string.Empty;

            if (resolutionNote.Length > 500)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Resolution note cannot exceed 500 characters."
                };

            report.Status = model.Status;
            report.ResolutionNote = string.IsNullOrWhiteSpace(resolutionNote)
                ? null
                : resolutionNote;
            report.ResolvedAt = DateTime.UtcNow;

            await _reportRepository.UpdateAsync(report);

            return new ServiceResult
            {
                Success = true,
                Message = "Report moderation status updated successfully."
            };
        }

        // Converts the database entity into a ViewModel.
        private static UserReportViewModel MapToViewModel(UserReport report)
        {
            return new UserReportViewModel
            {
                Id = report.Id,
                FeedbackId = report.FeedbackId,
                ReportedByUserId = report.ReportedByUserId,
                ReportedByUserName = report.ReportedByUser?.FullName ?? "Unknown",
                FeedbackReviewerName = report.Feedback?.Reviewer?.FullName ?? "Unknown",
                Reason = report.Reason,
                Status = report.Status,
                ResolutionNote = report.ResolutionNote,
                CreatedAt = report.CreatedAt,
                ResolvedAt = report.ResolvedAt
            };
        }
    }
}
