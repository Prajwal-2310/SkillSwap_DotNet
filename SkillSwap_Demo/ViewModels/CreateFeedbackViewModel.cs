
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.ViewModels
{
    public class CreateFeedbackViewModel
    {
        // Identifies the learning session being reviewed.
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid learning session.")]
        public int LearningSessionId { get; set; }

        // Identifies the skill for which feedback is being submitted.
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid skill.")]
        public int SkillId { get; set; }

        // Rating given to the learning partner.
        [Range(1, 5,
            ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        // Written feedback about the learning experience.
        [Required]
        [StringLength(500, MinimumLength = 10,
            ErrorMessage = "Comments must be between 10 and 500 characters.")]
        public string Comments { get; set; } = string.Empty;
    }
}
