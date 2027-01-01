using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.ViewModels
{
    public class CreateLearningSessionViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid exchange request.")]
        public int ExchangeRequestId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Title should be between 3 and 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public DateTime ScheduledDate { get; set; }

        [Range(15, 240,
            ErrorMessage = "Duration must be between 15 and 240 minutes.")]
        public int Duration { get; set; }

        [EnumDataType(typeof(LearningMode))]
        public LearningMode LearningMode { get; set; } = LearningMode.ONLINE;

        [StringLength(500,
            ErrorMessage = "Notes should not exceed 500 characters.")]
        public string? Notes { get; set; }
    }
}