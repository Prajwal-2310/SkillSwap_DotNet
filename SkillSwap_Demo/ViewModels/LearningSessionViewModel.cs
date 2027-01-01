using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.ViewModels
{
    public class LearningSessionViewModel
    {
        public int Id { get; set; }

        public int ExchangeRequestId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime ScheduledDate { get; set; }

        public int Duration { get; set; }

        public LearningMode LearningMode { get; set; }

        public string? Notes { get; set; }

        public LearningSessionStatus Status { get; set; }

        public bool SenderConfirmed { get; set; }

        public bool ReceiverConfirmed { get; set; }

        public string CreatedByUserId { get; set; } = string.Empty;

        public string CreatedByUserName { get; set; } = string.Empty;

        public string SenderId { get; set; } = string.Empty;

        public string SenderName { get; set; } = string.Empty;

        public string ReceiverId { get; set; } = string.Empty;

        public string ReceiverName { get; set; } = string.Empty;
    }
}