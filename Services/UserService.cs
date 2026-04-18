using Kindo.Models;
using Kindo.Repositories;
using Kindo.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kindo.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFollowRepository _followRepository;
        private readonly IBadgeRepository _badgeRepository;
        private readonly IKindoRepository _kindoRepository;
        private readonly IReactionRepository _reactionRepository;
        private readonly IBadgeService _badgeService;
        private readonly Kindo.Data.KindoDbContext _context;

        public UserService(
            UserManager<ApplicationUser> userManager,
            IFollowRepository followRepository,
            IBadgeRepository badgeRepository,
            IKindoRepository kindoRepository,
            IReactionRepository reactionRepository,
            IBadgeService badgeService,
            Kindo.Data.KindoDbContext context)
        {
            _userManager = userManager;
            _followRepository = followRepository;
            _badgeRepository = badgeRepository;
            _kindoRepository = kindoRepository;
            _reactionRepository = reactionRepository;
            _badgeService = badgeService;
            _context = context;
        }

        public async Task<ProfileViewModel> GetProfileAsync(string userId, string? currentUserId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) throw new Exception("User not found");

            var followers = await _followRepository.GetFollowerCountAsync(userId);
            var following = await _followRepository.GetFollowingCountAsync(userId);
            var totalKindos = await _kindoRepository.GetUserKindoCountAsync(userId);
            var streak = await _kindoRepository.GetConsecutiveDaysAsync(userId);
            
            var kindoPage = await _kindoRepository.GetByUserIdAsync(userId, 1, 10, currentUserId);
            var maxDepth = 0;
            if (kindoPage.Any())
            {
                foreach (var k in kindoPage)
                {
                    try
                    {
                        var d = await _kindoRepository.GetRippleDepthAsync(k.Id);
                        if (d > maxDepth) maxDepth = d;
                    }
                    catch
                    {
                    }
                }
            }

            var isFollowing = !string.IsNullOrEmpty(currentUserId) 
                && await _followRepository.IsFollowingAsync(currentUserId, userId);

            var userBadges = await _badgeRepository.GetUserBadgesAsync(userId);
            var kindoIds = kindoPage.Select(k => k.Id).ToList();

            var commentCounts = kindoIds.Count == 0
                ? new Dictionary<int, int>()
                : await _context.Comments
                    .Where(c => kindoIds.Contains(c.KindoActId))
                    .GroupBy(c => c.KindoActId)
                    .Select(g => new { KindoId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.KindoId, x => x.Count);

            var plantedSeedCounts = new Dictionary<int, int>();
            var movedMeCounts = new Dictionary<int, int>();
            var willDoThisCounts = new Dictionary<int, int>();

            if (kindoIds.Count != 0)
            {
                var reactionCountRows = await _context.Reactions
                    .Where(r => kindoIds.Contains(r.KindoActId))
                    .GroupBy(r => r.KindoActId)
                    .Select(g => new
                    {
                        KindoId = g.Key,
                        PlantedSeed = g.Count(r => r.Type == Models.Enums.ReactionType.PlantedSeed),
                        MovedMe = g.Count(r => r.Type == Models.Enums.ReactionType.MovedMe),
                        WillDoThis = g.Count(r => r.Type == Models.Enums.ReactionType.WillDoThis)
                    })
                    .ToListAsync();

                plantedSeedCounts = reactionCountRows.ToDictionary(x => x.KindoId, x => x.PlantedSeed);
                movedMeCounts = reactionCountRows.ToDictionary(x => x.KindoId, x => x.MovedMe);
                willDoThisCounts = reactionCountRows.ToDictionary(x => x.KindoId, x => x.WillDoThis);
            }

            var savedKindoIds = new HashSet<int>();
            var reactedSeedIds = new HashSet<int>();
            var reactedMovedMeIds = new HashSet<int>();
            var reactedWillDoThisIds = new HashSet<int>();

            if (!string.IsNullOrEmpty(currentUserId) && kindoIds.Count != 0)
            {
                savedKindoIds = (await _context.SavedKindos
                        .Where(sk => sk.UserId == currentUserId && kindoIds.Contains(sk.KindoActId))
                        .Select(sk => sk.KindoActId)
                        .ToListAsync())
                    .ToHashSet();

                var userReactions = await _context.Reactions
                    .Where(r => r.UserId == currentUserId && kindoIds.Contains(r.KindoActId))
                    .Select(r => new { r.KindoActId, r.Type })
                    .ToListAsync();

                reactedSeedIds = userReactions
                    .Where(r => r.Type == Models.Enums.ReactionType.PlantedSeed)
                    .Select(r => r.KindoActId)
                    .ToHashSet();

                reactedMovedMeIds = userReactions
                    .Where(r => r.Type == Models.Enums.ReactionType.MovedMe)
                    .Select(r => r.KindoActId)
                    .ToHashSet();

                reactedWillDoThisIds = userReactions
                    .Where(r => r.Type == Models.Enums.ReactionType.WillDoThis)
                    .Select(r => r.KindoActId)
                    .ToHashSet();
            }

            var vm = new ProfileViewModel
            {
                UserId = user.Id,
                DisplayName = user.DisplayName ?? user.UserName ?? "User",
                AvatarUrl = user.AvatarUrl ?? "/images/default-avatar.png",
                Bio = user.Bio,
                City = user.City,
                Country = user.Country,
                JoinedAt = user.JoinedAt,
                TotalKindos = totalKindos,
                FollowersCount = followers,
                FollowingCount = following,
                LongestStreak = streak,
                GlobalRippleDepth = maxDepth,
                IsCurrentUser = userId == currentUserId,
                IsFollowing = isFollowing,
                ShowFollowersToOthers = user.ShowFollowersToOthers,
                ShowFollowingToOthers = user.ShowFollowingToOthers,
                
                Badges = userBadges
                    .Where(ub => ub.Badge != null)
                    .Select(ub => new BadgeViewModel
                    {
                        Name = ub.Badge.Name,
                        Description = ub.Badge.Description ?? "",
                        IconName = ub.Badge.IconName,
                        EarnedAt = ub.EarnedAt
                    }).ToList(),
                
                RecentKindos = new List<KindoViewModel>() // Will populate in the next step
            };

            foreach (var k in kindoPage)
            {
                var kvm = new KindoViewModel
                {
                    Id = k.Id,
                    Title = k.Title,
                    Description = k.Description,
                    PostedAt = k.PostedAt,
                    City = k.City,
                    Country = k.Country,
                    MediaUrls = k.MediaUrls,
                    IsAnonymous = k.IsAnonymous,
                    AuthorId = k.IsAnonymous ? null : k.UserId,
                    AuthorName = k.IsAnonymous ? "Anonymous" : user.DisplayName,
                    AuthorAvatarUrl = k.IsAnonymous ? null : user.AvatarUrl,
                    CommentCount = commentCounts.GetValueOrDefault(k.Id, 0),
                    Tags = k.KindoTags?.Select(t => t.Tag.Name).ToList() ?? new List<string>(),
                    CurrentUserId = currentUserId,
                    IsSavedByCurrentUser = savedKindoIds.Contains(k.Id)
                };

                kvm.PlantedSeedCount = plantedSeedCounts.GetValueOrDefault(k.Id, 0);
                kvm.MovedMeCount = movedMeCounts.GetValueOrDefault(k.Id, 0);
                kvm.WillDoThisCount = willDoThisCounts.GetValueOrDefault(k.Id, 0);

                if (!string.IsNullOrEmpty(currentUserId))
                {
                    kvm.UserHasReactedPlantedSeed = reactedSeedIds.Contains(k.Id);
                    kvm.UserHasReactedMovedMe = reactedMovedMeIds.Contains(k.Id);
                    kvm.UserHasReactedWillDoThis = reactedWillDoThisIds.Contains(k.Id);
                }

                vm.RecentKindos.Add(kvm);
            }

            return vm;
        }

        public async Task<bool> ToggleFollowAsync(string followerId, string followedId)
        {
            if (followerId == followedId) return false;

            var existing = await _followRepository.GetAsync(followerId, followedId);
            if (existing != null)
            {
                await _followRepository.DeleteAsync(existing);
                return false; // Unfollowed
            }
            else
            {
                await _followRepository.CreateAsync(new Follow
                {
                    FollowerUserId = followerId,
                    FollowedUserId = followedId,
                    CreatedAt = DateTime.UtcNow
                });
                await _badgeService.CheckAndAwardBadgesAsync(followedId);
                return true; // Followed
            }
        }

        public async Task UpdateProfileAsync(string userId, EditProfileViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.DisplayName = model.DisplayName;
                user.Bio = model.Bio;
                user.City = model.City;
                user.Country = model.Country;
                user.IsAnonymousByDefault = model.IsAnonymousByDefault;
                user.ShowFollowersToOthers = model.ShowFollowersToOthers;
                user.ShowFollowingToOthers = model.ShowFollowingToOthers;
                await _userManager.UpdateAsync(user);
            }
        }

        public async Task<List<UserSummaryViewModel>> GetFollowersAsync(string userId, string? currentUserId)
        {
            var follows = await _followRepository.GetFollowersAsync(userId);
            var results = new List<UserSummaryViewModel>();

            foreach (var f in follows)
            {
                results.Add(new UserSummaryViewModel
                {
                    UserId = f.FollowerUserId,
                    DisplayName = f.Follower.DisplayName ?? f.Follower.UserName ?? "User",
                    AvatarUrl = f.Follower.AvatarUrl,
                    IsFollowing = !string.IsNullOrEmpty(currentUserId) && await _followRepository.IsFollowingAsync(currentUserId, f.FollowerUserId)
                });
            }

            return results;
        }

        public async Task<List<UserSummaryViewModel>> GetFollowingAsync(string userId, string? currentUserId)
        {
            var follows = await _followRepository.GetFollowingAsync(userId);
            var results = new List<UserSummaryViewModel>();

            foreach (var f in follows)
            {
                results.Add(new UserSummaryViewModel
                {
                    UserId = f.FollowedUserId,
                    DisplayName = f.Followed.DisplayName ?? f.Followed.UserName ?? "User",
                    AvatarUrl = f.Followed.AvatarUrl,
                    IsFollowing = !string.IsNullOrEmpty(currentUserId) && await _followRepository.IsFollowingAsync(currentUserId, f.FollowedUserId)
                });
            }

            return results;
        }

        public async Task UpdateSettingsAsync(string userId, SettingsViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsAnonymousByDefault = model.IsAnonymousByDefault;
                user.ShowFollowersToOthers = model.ShowFollowersToOthers;
                user.ShowFollowingToOthers = model.ShowFollowingToOthers;
                await _userManager.UpdateAsync(user);
            }
        }
    }
}
