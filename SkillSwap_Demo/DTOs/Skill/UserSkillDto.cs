using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.DTOs.Skill
{
    public class UserSkillDto
    {
        public int Id { get; set; }

        public int SkillId { get; set; }

        public string SkillName { get; set; } = string.Empty;

        public SkillType SkillType { get; set; }

        public ProficiencyLevel ProficiencyLevel { get; set; }

        public string? Description { get; set; }
    }
}