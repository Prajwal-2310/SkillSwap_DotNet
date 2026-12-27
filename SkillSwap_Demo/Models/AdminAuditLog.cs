
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.Models
{
    public class AdminAuditLog
    {
        public int Id { get; set; }

        [Required]
        public string AdminUserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Action should be between 3 and 100 characters.")]
        public string Action { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "Target entity should not exceed 100 characters.")]
        public string TargetEntity { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Target ID should not exceed 100 characters.")]
        public string? TargetId { get; set; }

        [StringLength(500, ErrorMessage = "Details should not exceed 500 characters.")]
        public string? Details { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser AdminUser { get; set; } = null!;
    }
}
