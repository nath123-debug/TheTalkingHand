using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TheTalkingHand.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(120)]
        public string FullName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<TranslationHistory> TranslationHistories { get; set; } = new List<TranslationHistory>();
        public ICollection<SystemFeedback> SystemFeedbacks { get; set; } = new List<SystemFeedback>();
    }
}