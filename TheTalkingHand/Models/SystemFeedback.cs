using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TheTalkingHand.Models
{
    public class SystemFeedback
    {
        [Key]
        public int FeedbackId { get; set; }

        public string? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [Required]
        [StringLength(50)]
        public string FeedbackType { get; set; } = "General"; // Bug, Suggestion, GestureRequest, General

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}