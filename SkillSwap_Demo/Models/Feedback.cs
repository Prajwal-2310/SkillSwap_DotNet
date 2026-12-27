using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        [Required]
        public string ReviewerId { get; set; } = string.Empty;

        [Required]
        public string RevieweeId { get; set; } = string.Empty;

        public int ExchangeRequestId { get; set; }

        public int LearningSessionId { get; set; }

        public int SkillId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(500,MinimumLength = 10, ErrorMessage = "Comments should Between 10 to 500 characters.")]
        public string? Comments { get; set; }

        public FeedbackStatus Status { get; set; } = FeedbackStatus.PENDING;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser Reviewer { get; set; } = null!;

        public ApplicationUser Reviewee { get; set; } = null!;

        public LearningSession LearningSession { get; set; } = null!;

        public Skill Skill { get; set; } = null!;

        public ExchangeRequest ExchangeRequest { get; set; } = null!;

        public ICollection<UserReport> Reports { get; set; } = new List<UserReport>();


    }
}
