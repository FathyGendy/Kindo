using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindo.Models
{
    public class Badge
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Lucide icon name (e.g. "zap", "globe", "flame") — no emojis.
        /// </summary>
        [MaxLength(50)]
        public string IconName { get; set; } = "award";

        /// <summary>
        /// Unique key used by the badge engine to identify this badge programmatically.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Key { get; set; } = null!;

        /// <summary>
        /// Threshold value for the badge criteria (e.g., 30 for "30-Day Streak").
        /// </summary>
        public int? Threshold { get; set; }

        public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
    }

    public class UserBadge
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; } = null!;

        public int BadgeId { get; set; }
        [ForeignKey("BadgeId")]
        public Badge Badge { get; set; } = null!;

        public DateTime EarnedAt { get; set; } = DateTime.UtcNow;
    }
}
