
using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.Models
{
    public class LearningSession
    {
        public int Id { get; set; }

        public int ExchangeRequestId { get; set; }

        [Required]
        public string CreatedByUserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title should be between 3 and 100 characters.")]
        public string Title { get; set; } = string.Empty;

        public DateTime ScheduledDate { get; set; }

        [Range(15, 240, ErrorMessage = "Duration must be between 15 and 240 minutes.")]
        public int Duration { get; set; }

        public LearningMode LearningMode { get; set; } = LearningMode.ONLINE;

        [StringLength(500,ErrorMessage = "Notes should not exceed 500 characters.")]
        public string? Notes { get; set; }

        public LearningSessionStatus Status { get; set; } = LearningSessionStatus.SCHEDULED;

        public bool SenderConfirmed { get; set; } = false;

        public bool ReceiverConfirmed { get; set; } = false;

        public ApplicationUser CreatedByUser { get; set; } = null!;

        public ExchangeRequest ExchangeRequest { get; set; } = null!;

        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
