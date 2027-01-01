
using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.ViewModels
{
    public class ReportStatusUpdateViewModel
    {
        // The new status selected by the admin.
        [Required]
        public ReportStatus Status { get; set; }

        // Explanation of the admin's decision.
        [StringLength(500, ErrorMessage = "Resolution note cannot exceed 500 characters.")]
        public string? ResolutionNote { get; set; }
    }
}
