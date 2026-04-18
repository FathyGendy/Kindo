using System.ComponentModel.DataAnnotations;
using Kindo.Models;

namespace Kindo.ViewModels
{
    public class ProfileViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public DateTime JoinedAt { get; set; }

        public int TotalKindos { get; set; }
        public int FollowersCount { get; set; }
        public int FollowingCount { get; set; }
        public int LongestStreak { get; set; }
        public int GlobalRippleDepth { get; set; } // Max depth of any of their chains

        public bool IsCurrentUser { get; set; }
        public bool IsFollowing { get; set; }
        public bool ShowFollowersToOthers { get; set; }
        public bool ShowFollowingToOthers { get; set; }

        public List<BadgeViewModel> Badges { get; set; } = new List<BadgeViewModel>();
        public List<KindoViewModel> RecentKindos { get; set; } = new List<KindoViewModel>();
    }

    public class BadgeViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconName { get; set; } = string.Empty;
        public DateTime EarnedAt { get; set; }
    }

    public class EditProfileViewModel
    {
        [Required]
        [MaxLength(100)]
        public string DisplayName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Bio { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        public bool IsAnonymousByDefault { get; set; }
        public bool ShowFollowersToOthers { get; set; }
        public bool ShowFollowingToOthers { get; set; }

        public Microsoft.AspNetCore.Http.IFormFile? ProfileImage { get; set; }
        public string? CurrentAvatarUrl { get; set; }
    }

    public class UserSummaryViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public bool IsFollowing { get; set; }
    }

    public class SettingsViewModel
    {
        public bool IsAnonymousByDefault { get; set; }
        public bool ShowFollowersToOthers { get; set; }
        public bool ShowFollowingToOthers { get; set; }
    }
}
