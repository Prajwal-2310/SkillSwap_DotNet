
using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.DTOs.User
{
    public class UpdateProfileDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Location { get; set; }

        [EnumDataType(typeof(LearningMode))]
        public LearningMode LearningMode { get; set; }

        [StringLength(200)]
        public string? Availability { get; set; }
    }
}
