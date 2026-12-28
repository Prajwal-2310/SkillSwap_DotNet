
using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.DTOs.User
{
    public class UserProfileDto
    {
        public string Id { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Location { get; set; }

        [EnumDataType(typeof(LearningMode),
        ErrorMessage = "Invalid learning mode.")]
        public LearningMode LearningMode { get; set; } = LearningMode.ONLINE;

        public string? Availability { get; set; }

        public bool IsActive { get; set; }
    }
}
