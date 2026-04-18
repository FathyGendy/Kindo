using Kindo.Models;
using Kindo.Models.Enums;

namespace Kindo.Repositories
{
    public interface IReactionRepository
    {
        Task<Reaction?> GetAsync(string userId, int kindoActId, ReactionType type);
        Task<List<Reaction>> GetByKindoIdAsync(int kindoActId);
        Task<Dictionary<ReactionType, int>> GetCountsAsync(int kindoActId);
        Task<List<ReactionType>> GetUserReactionsAsync(string userId, int kindoActId);
        Task<Reaction> CreateAsync(Reaction reaction);
        Task DeleteAsync(Reaction reaction);
        Task SaveChangesAsync();
    }

    public interface ICommentRepository
    {
        Task<List<Comment>> GetByKindoIdAsync(int kindoActId, int page, int pageSize);
        Task<int> GetCountAsync(int kindoActId);
        Task<Comment> CreateAsync(Comment comment);
        Task SaveChangesAsync();
    }

    public interface IReportRepository
    {
        Task<Report> CreateAsync(Report report);
        Task SaveChangesAsync();
    }

    public interface IChallengeRepository
    {
        Task<Challenge?> GetByIdAsync(int id);
        Task<Challenge?> GetByIdWithDetailsAsync(int id);
        Task<List<Challenge>> GetActiveAsync(int page, int pageSize);
        Task<List<Challenge>> GetByUserAsync(string userId);
        Task<List<Challenge>> GetExpiredUnmarkedAsync();
        Task<bool> IsParticipantAsync(string userId, int challengeId);
        Task<bool> HasCompletedAsync(string userId, int challengeId);
        Task<Challenge> CreateAsync(Challenge challenge);
        Task<ChallengeParticipant> AddParticipantAsync(ChallengeParticipant participant);
        Task<ChallengeCompletion> AddCompletionAsync(ChallengeCompletion completion);
        Task SaveChangesAsync();
    }

    public interface IBadgeRepository
    {
        Task<List<Badge>> GetAllAsync();
        Task<Badge?> GetByKeyAsync(string key);
        Task<List<UserBadge>> GetUserBadgesAsync(string userId);
        Task<bool> HasBadgeAsync(string userId, string badgeKey);
        Task<UserBadge> AwardBadgeAsync(UserBadge userBadge);
        Task SaveChangesAsync();
    }

    public interface IFollowRepository
    {
        Task<Follow?> GetAsync(string followerUserId, string followedUserId);
        Task<int> GetFollowerCountAsync(string userId);
        Task<int> GetFollowingCountAsync(string userId);
        Task<List<Follow>> GetFollowersAsync(string userId);
        Task<List<Follow>> GetFollowingAsync(string userId);
        Task<bool> IsFollowingAsync(string followerUserId, string followedUserId);
        Task<Follow> CreateAsync(Follow follow);
        Task DeleteAsync(Follow follow);
        Task SaveChangesAsync();
    }

    public interface INotificationRepository
    {
        Task<List<Notification>> GetByUserIdAsync(string userId, int page, int pageSize);
        Task<int> GetUnreadCountAsync(string userId);
        Task<Notification> CreateAsync(Notification notification);
        Task MarkAsReadAsync(int notificationId);
        Task MarkAllAsReadAsync(string userId);
        Task SaveChangesAsync();
    }

    public interface IImpactMapRepository
    {
        Task<List<LocationData>> GetUserImpactLocationsAsync(string userId);
        Task<List<LocationData>> GetGlobalLocationsAsync();
    }

    /// <summary>
    /// Simple DTO for geo data used by the impact map.
    /// </summary>
    public class LocationData
    {
        public string? City { get; set; }
        public string? Country { get; set; }
        public int Count { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
