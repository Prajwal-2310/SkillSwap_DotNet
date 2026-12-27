using Microsoft.AspNetCore.Identity;
using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage ="Name Should not be empty")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name should not exceed 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Location should not exceed 100 characters.")]
        public string? Location { get; set; }


        public LearningMode LearningMode { get; set; } = LearningMode.ONLINE;

        [StringLength(200, ErrorMessage = "Availability should not exceed 200 characters.")]
        public string? Availability { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
        public ICollection<ExchangeRequest> SentRequests { get; set; } = new List<ExchangeRequest>();
        public ICollection<ExchangeRequest> ReceivedRequests { get; set; } = new List<ExchangeRequest>();
        public ICollection<LearningSession> CreatedSessions { get; set; } = new List<LearningSession>();

        public ICollection<Feedback> GivenFeedbacks { get; set; } = new List<Feedback>();
        public ICollection<Feedback> ReceivedFeedbacks { get; set; } = new List<Feedback>();
        public ICollection<UserReport> SubmittedReports { get; set; } = new List<UserReport>();
        public ICollection<AdminAuditLog> AdminAuditLogs { get; set; } = new List<AdminAuditLog>();
    }
}
