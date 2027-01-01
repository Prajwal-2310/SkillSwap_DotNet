using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.DTOs.Auth
{
    public class RegisterUserDto
    {
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string? Location { get; set; }

        public LearningMode LearningMode { get; set; }

        public string? Availability { get; set; }
    }
}
