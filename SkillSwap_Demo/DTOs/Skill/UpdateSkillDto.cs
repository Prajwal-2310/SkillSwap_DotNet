using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.DTOs.Skill
{
    public class UpdateSkillDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }
    }
}