using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Kindo.Models
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(100)]
        public string? DisplayName { get; set; }

        [MaxLength(500)]
        public string? AvatarUrl { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [MaxLength(500)]
        public string? Bio { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public bool IsAnonymousByDefault { get; set; } = false;
        public bool ShowFollowersToOthers { get; set; } = true;
        public bool ShowFollowingToOthers { get; set; } = true;

        public DateTime? LastSeenAtUtc { get; set; }

        public ICollection<KindoAct> Kindos { get; set; } = new List<KindoAct>();
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Challenge> CreatedChallenges { get; set; } = new List<Challenge>();
        public ICollection<ChallengeParticipant> ChallengeParticipations { get; set; } = new List<ChallengeParticipant>();
        public ICollection<ChallengeCompletion> ChallengeCompletions { get; set; } = new List<ChallengeCompletion>();
        public ICollection<UserBadge> UserBadges { get; set; } = new List<UserBadge>();
        public ICollection<Follow> Followers { get; set; } = new List<Follow>();
        public ICollection<Follow> Following { get; set; } = new List<Follow>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<SavedKindo> SavedKindos { get; set; } = new List<SavedKindo>();
    }
}
