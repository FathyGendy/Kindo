using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindo.Models
{
    public enum KindoVisibility
    {
        Public = 0,
        FollowersOnly = 1,
        OnlyMe = 2
    }

    /// <summary>
    /// The core entity — a single act of kindness.
    /// Self-referencing ParentKindoId creates the ripple chain.
    /// </summary>
    public class KindoAct
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(3000)]
        public string Description { get; set; } = null!;

        public List<string> MediaUrls { get; set; } = new();

        public bool IsAnonymous { get; set; } = false;

        public KindoVisibility Visibility { get; set; } = KindoVisibility.Public;

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        public int? ParentKindoId { get; set; }
        [ForeignKey("ParentKindoId")]
        public KindoAct? ParentKindo { get; set; }
        public ICollection<KindoAct> ChildKindos { get; set; } = new List<KindoAct>();

        public ICollection<KindoTag> KindoTags { get; set; } = new List<KindoTag>();
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
        public ICollection<SavedKindo> SavedBy { get; set; } = new List<SavedKindo>();
    }
}
