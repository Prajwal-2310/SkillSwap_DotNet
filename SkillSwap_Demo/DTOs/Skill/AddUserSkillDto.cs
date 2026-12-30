using System.ComponentModel.DataAnnotations;
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.DTOs.Skill
{
    public class AddUserSkillDto
    {
        [Required]
        public int SkillId { get; set; }

        [Required]
        public SkillType SkillType { get; set; }

        [Required]
        public ProficiencyLevel ProficiencyLevel { get; set; }

        [StringLength(250)]
        public string? Description { get; set; }
    }
}