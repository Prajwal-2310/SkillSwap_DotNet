using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.ViewModels
{
    public class MatchResultViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Location { get; set; }
        public SkillMatchType MatchType { get; set; }
        public int MatchScore { get; set; }
        public List<string> CanTeachMe { get; set; } = new List<string>();
        public List<string> CanLearnFromMe { get; set; } = new List<string>();
        public bool LearningModeCompatible { get; set; }
        public bool AvailabilityCompatible { get; set; }


    }
}
