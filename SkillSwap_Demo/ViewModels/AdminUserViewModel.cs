
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.ViewModels
{
    public class AdminUserViewModel
    {
        // Unique Identity ID of the user.
        public string Id { get; set; } = string.Empty;

        // Basic user information.
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Location { get; set; }

        // User's preferred learning mode.
        public LearningMode LearningMode { get; set; }

        // User account status.
        public bool IsActive { get; set; }

        // Account creation date.
        public DateTime CreatedAt { get; set; }

        // Role assigned to the user.
        public string Role { get; set; } = "User";
    }
}
