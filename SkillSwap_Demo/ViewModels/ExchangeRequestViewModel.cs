
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.ViewModels
{
    public class ExchangeRequestViewModel
    {
        public int Id { get; set; }

        public string SenderId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;

        public string ReceiverId { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;

        public int OfferedSkillId { get; set; }
        public string OfferedSkillName { get; set; } = string.Empty;

        public int RequestedSkillId { get; set; }
        public string RequestedSkillName { get; set; } = string.Empty;

        public string? Message { get; set; }

        public ExchangeRequestStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
