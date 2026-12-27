using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.Models
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name should be between 2 and 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Description should not exceed 250 characters.")]
        public string? Description { get; set; } 

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
        public ICollection<ExchangeRequest> OfferedInRequests { get; set; } = new List<ExchangeRequest>();
        public ICollection<ExchangeRequest> RequestedInRequests { get; set; } = new List<ExchangeRequest>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
