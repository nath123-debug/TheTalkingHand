using System.ComponentModel.DataAnnotations;
using TheTalkingHand.Models;

namespace TheTalkingHand.ViewModels
{
    public class ProfileViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<TranslationHistory> TranslationHistories { get; set; } = new();

        [Required]
        public string FeedbackType { get; set; } = "General";

        [Required]
        [StringLength(1000, MinimumLength = 5)]
        public string FeedbackMessage { get; set; } = string.Empty;
    }
}