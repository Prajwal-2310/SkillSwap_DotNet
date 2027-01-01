
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.ViewModels
{
    public class UserReportViewModel
    {
        // Unique report ID.
        public int Id { get; set; }

        // Feedback associated with this report.
        public int FeedbackId { get; set; }

        // User who submitted the report.
        public string ReportedByUserId { get; set; } = string.Empty;

        public string ReportedByUserName { get; set; } = string.Empty;

        // Feedback author information.
        public string FeedbackReviewerName { get; set; } = string.Empty;

        // Reason provided for reporting the feedback.
        public string Reason { get; set; } = string.Empty;

        // Current report status.
        public ReportStatus Status { get; set; }

        // Admin's resolution information.
        public string? ResolutionNote { get; set; }

        // Report creation date.
        public DateTime CreatedAt { get; set; }

        // Date when the report was resolved.
        public DateTime? ResolvedAt { get; set; }
    }
}
