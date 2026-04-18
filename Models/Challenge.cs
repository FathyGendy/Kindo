using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindo.Models
{
    public class Challenge
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CreatorUserId { get; set; } = null!;
        [ForeignKey("CreatorUserId")]
        public ApplicationUser Creator { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(3000)]
        public string Description { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired { get; set; } = false;

        public ICollection<ChallengeParticipant> Participants { get; set; } = new List<ChallengeParticipant>();
        public ICollection<ChallengeCompletion> Completions { get; set; } = new List<ChallengeCompletion>();
    }

    public class ChallengeParticipant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; } = null!;

        public int ChallengeId { get; set; }
        [ForeignKey("ChallengeId")]
        public Challenge Challenge { get; set; } = null!;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }

    public class ChallengeCompletion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; } = null!;

        public int ChallengeId { get; set; }
        [ForeignKey("ChallengeId")]
        public Challenge Challenge { get; set; } = null!;

        public int KindoActId { get; set; }
        [ForeignKey("KindoActId")]
        public KindoAct KindoAct { get; set; } = null!;

        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    }
}
