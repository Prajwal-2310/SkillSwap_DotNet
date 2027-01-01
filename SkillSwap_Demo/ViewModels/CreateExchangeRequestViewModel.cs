
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SkillSwap_Demo.ViewModels
{
    public class CreateExchangeRequestViewModel
    {
        [Required(ErrorMessage = "Please select a receiver.")]
        public string ReceiverId { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid offered skill.")]
        public int OfferedSkillId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid requested skill.")]
        public int RequestedSkillId { get; set; }

        [StringLength(500, ErrorMessage = "Message cannot exceed 500 characters.")]
        public string? Message { get; set; }

        public List<SelectListItem> Receivers { get; set; } = new();
        public List<SelectListItem> OfferedSkills { get; set; } = new();
        public List<SelectListItem> RequestedSkills { get; set; } = new();
    }
}
