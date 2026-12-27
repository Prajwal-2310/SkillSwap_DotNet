using SkillSwap_Demo.Enums;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.Models
{
    public class UserSkill
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int SkillId { get; set; }

        public SkillType SkillType { get; set; }

        public ProficiencyLevel ProficiencyLevel { get; set; }

        [StringLength(250, ErrorMessage = "Description should not exceed 250 characters.")]
        public string? Description { get; set; }

        public ApplicationUser User { get; set; } = null!;
        public Skill Skill { get; set; } = null!;


    }
}
