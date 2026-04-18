using System.ComponentModel.DataAnnotations;

namespace Kindo.ViewModels
{
    public class ChallengeViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CreatorId { get; set; } = string.Empty;
        public string CreatorName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired { get; set; }
        
        public int ParticipantCount { get; set; }
        public int CompletionCount { get; set; }

        public bool UserIsParticipating { get; set; }
        public bool UserHasCompleted { get; set; }

        public List<string> RecentCompleterAvatars { get; set; } = new();
    }

    public class CreateChallengeViewModel
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(3000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int DurationDays { get; set; } = 7; // Default 7 days
    }
}
