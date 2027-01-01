
using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.ViewModels
{
    public class FeedbackModerationViewModel
    {
        // Feedback ID that the Admin is reviewing.
        public int FeedbackId { get; set; }

        // New moderation status selected by the Admin.
        [Required]
        public FeedbackStatus Status { get; set; }

        // Optional explanation for approving or rejecting feedback.
        [StringLength(500,
            ErrorMessage = "Admin remarks cannot exceed 500 characters.")]
        public string? AdminRemarks { get; set; }
    }
}
