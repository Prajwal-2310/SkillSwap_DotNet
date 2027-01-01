
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.ViewModels
{
    public class CreateUserReportViewModel
    {
        // Identifies the feedback being reported.
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select valid feedback.")]
        public int FeedbackId { get; set; }

        // Reason for reporting the feedback.
        [Required]
        [StringLength(500, MinimumLength = 10,
            ErrorMessage = "Report reason must be between 10 and 500 characters.")]
        public string Reason { get; set; } = string.Empty;
    }
}
