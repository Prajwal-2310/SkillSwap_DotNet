using System.ComponentModel.DataAnnotations;
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.ViewModels
{
    public class CreateUserSkillViewModel
    {
        [Required(ErrorMessage = "Please select a skill.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid skill.")]
        public int SkillId { get; set; }

        [Required]
        [EnumDataType(typeof(SkillType))]
        public SkillType SkillType { get; set; }

        [Required]
        [EnumDataType(typeof(ProficiencyLevel))]
        public ProficiencyLevel ProficiencyLevel { get; set; }

        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string? Description { get; set; }
    }
}