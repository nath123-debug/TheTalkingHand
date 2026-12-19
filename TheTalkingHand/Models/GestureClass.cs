using System.ComponentModel.DataAnnotations;

namespace TheTalkingHand.Models
{
    public class GestureClass
    {
        [Key]
        public int GestureClassId { get; set; }

        [Required]
        [StringLength(50)]
        public string GestureName { get; set; } = string.Empty; // Internal class key matching TF.js output label

        [Required]
        [StringLength(150)]
        public string Meaning { get; set; } = string.Empty; // Spoken/displayed phrase

        [StringLength(500)]
        public string Description { get; set; } = string.Empty; // Physical hand formation guide

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<TranslationHistory> TranslationHistories { get; set; } = new List<TranslationHistory>();
    }
}