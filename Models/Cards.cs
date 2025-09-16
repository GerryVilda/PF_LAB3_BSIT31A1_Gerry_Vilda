using System.ComponentModel.DataAnnotations;

namespace PF_LAB3_BSIT31A1_Gerry_Vilda.Models
{
    public enum Rarity { Common, Uncommon, Rare, Epic, Legendary }

    public class Card
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public Rarity Rarity { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        // stored relative path to wwwroot (e.g. /images/cards/abc.png)
        [Display(Name = "Character Image")]
        public string? ImagePath { get; set; }

        // Optional: link to creator
        public string? CreatedById { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
