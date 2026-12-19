using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TheTalkingHand.Models
{
    public class TranslationHistory
    {
        [Key]
        public int TranslationId { get; set; }

        public string? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        public int? GestureClassId { get; set; }

        [ForeignKey(nameof(GestureClassId))]
        public GestureClass? GestureClass { get; set; }

        [Required]
        [StringLength(250)]
        public string RecognizedText { get; set; } = string.Empty;

        [Range(0.0, 1.0)]
        public double ConfidenceScore { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}