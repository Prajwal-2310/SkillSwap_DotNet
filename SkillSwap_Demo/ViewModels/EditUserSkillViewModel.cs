using System.ComponentModel.DataAnnotations;
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.ViewModels
{
    public class EditUserSkillViewModel
    {
        public int Id { get; set; }

        public string SkillName { get; set; } = string.Empty;

        public SkillType SkillType { get; set; }

        [Required]
        [EnumDataType(typeof(ProficiencyLevel))]
        public ProficiencyLevel ProficiencyLevel { get; set; }

        [StringLength(250)]
        public string? Description { get; set; }
    }
}