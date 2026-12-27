
using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.Models
{
    public class UserReport
    {
        public int Id { get; set; }

        [Required]
        public int FeedbackId { get; set; }

        [Required]
        public string ReportedByUserId { get; set; } = string.Empty;

        [Required]
        [StringLength(500, MinimumLength = 10,ErrorMessage = "Reason should be between 10 and 500 characters.")]
        public string Reason { get; set; } = string.Empty;

        public ReportStatus Status { get; set; } = ReportStatus.PENDING;

        [StringLength(500,ErrorMessage = "Resolution note should not exceed 500 characters.")]
        public string? ResolutionNote { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ResolvedAt { get; set; }

        public Feedback Feedback { get; set; } = null!;

        public ApplicationUser ReportedByUser { get; set; } = null!;
    }
}
