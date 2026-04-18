using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Kindo.Models.Enums;

namespace Kindo.Models
{
    public class Reaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; } = null!;

        public int KindoActId { get; set; }
        [ForeignKey("KindoActId")]
        public KindoAct KindoAct { get; set; } = null!;

        public ReactionType Type { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
