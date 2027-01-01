
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.ViewModels
{
    public class FeedbackViewModel
    {
        // Unique feedback ID.
        public int Id { get; set; }

        // User who submitted the feedback.
        public string ReviewerId { get; set; } = string.Empty;

        public string ReviewerName { get; set; } = string.Empty;

        // User who received the feedback.
        public string RevieweeId { get; set; } = string.Empty;

        public string RevieweeName { get; set; } = string.Empty;

        // Related learning session.
        public int LearningSessionId { get; set; }

        public string SessionTitle { get; set; } = string.Empty;

        // Skill for which feedback was submitted.
        public int SkillId { get; set; }

        public string SkillName { get; set; } = string.Empty;

        // Feedback rating and comments.
        public int Rating { get; set; }

        public string Comments { get; set; } = string.Empty;

        // Feedback moderation status.
        public FeedbackStatus Status { get; set; }

        // Feedback submission date.
        public DateTime CreatedAt { get; set; }
    }
}
