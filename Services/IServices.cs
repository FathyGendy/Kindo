using Kindo.Models;
using Kindo.ViewModels;
using Microsoft.AspNetCore.Http;

namespace Kindo.Services
{
    public interface IKindoService
    {
        Task<FeedViewModel> GetFeedAsync(int page, int pageSize, string? tagFilter, string? cityFilter, string? countryFilter, string? userNameFilter, string? currentUserId = null);
        Task<FeedViewModel> GetFollowingFeedAsync(string userId, int page, int pageSize);
        Task<KindoViewModel?> GetKindoDetailsAsync(int id, string? currentUserId);
        Task<KindoAct> CreateAsync(CreateKindoViewModel model, string userId);
        Task DeleteAsync(int id, string userId);
        Task<object> GetRippleChainTreeDataAsync(int rootKindoId);
        Task<bool> ToggleSaveKindoAsync(int kindoActId, string userId);
        Task<List<KindoViewModel>> GetSavedKindosAsync(string userId);
    }

    public interface IReactionService
    {
        Task<bool> ToggleReactionAsync(int kindoId, string userId, string reactionType);
        Task<Dictionary<string, int>> GetReactionCountsAsync(int kindoId);
    }

    public interface ICommentService
    {
        Task<CommentViewModel> AddCommentAsync(int kindoId, string userId, string text);
        Task<List<CommentViewModel>> GetCommentsAsync(int kindoId, int page, int pageSize);
    }

    public interface IChallengeService
    {
        Task<List<ChallengeViewModel>> GetActiveChallengesAsync(int page, int pageSize, string? currentUserId);
        Task<ChallengeViewModel?> GetChallengeDetailsAsync(int id, string? currentUserId);
        Task<Challenge> CreateAsync(CreateChallengeViewModel model, string userId);
        Task<bool> AcceptChallengeAsync(int challengeId, string userId);
        Task<bool> CompleteChallengeAsync(int challengeId, string userId, int proofKindoId);
        Task ExpireChallengesAsync(); // For Hangfire job
    }

    public interface IUserService
    {
        Task<ProfileViewModel> GetProfileAsync(string userId, string? currentUserId);
        Task<bool> ToggleFollowAsync(string followerId, string followedId);
        Task UpdateProfileAsync(string userId, EditProfileViewModel model);
        Task<List<UserSummaryViewModel>> GetFollowersAsync(string userId, string? currentUserId);
        Task<List<UserSummaryViewModel>> GetFollowingAsync(string userId, string? currentUserId);
        Task UpdateSettingsAsync(string userId, SettingsViewModel model);
    }

    public interface IBadgeService
    {
        Task CheckAndAwardBadgesAsync(string userId); // Event driven
    }

    public interface IImpactMapService
    {
        Task<object> GetUserImpactMapDataAsync(string userId);
        Task<object> GetGlobalImpactMapDataAsync();
    }
}
