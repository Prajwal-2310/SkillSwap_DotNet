using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.Models
{
    public class ExchangeRequest
    {
        public int Id { get; set; }

        [Required]
        public string SenderId { get; set; } = string.Empty;

        [Required]
        public string ReceiverId { get; set; } = string.Empty;

        public int OfferedSkillId { get; set; }

        public int RequestedSkillId { get; set; }

        [StringLength(500, ErrorMessage = "Message should not exceed 500 characters.")]
        public string? Message { get; set; }

        public ExchangeRequestStatus Status { get; set; } = ExchangeRequestStatus.PENDING;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser Sender { get; set; } = null!;
        public ApplicationUser Receiver { get; set; } = null!;
        public Skill OfferedSkill { get; set; } = null!;
        public Skill RequestedSkill { get; set; } = null!;
        public ICollection<LearningSession> LearningSessions { get; set; } = new List<LearningSession>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
