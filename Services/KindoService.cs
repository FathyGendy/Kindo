using Kindo.Data;
using Kindo.Models;
using Kindo.Repositories;
using Kindo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Kindo.Services
{
    public class KindoService : IKindoService
    {
        private readonly IKindoRepository _kindoRepository;
        private readonly IReactionRepository _reactionRepository;
        private readonly IFollowRepository _followRepository;
        private readonly KindoDbContext _context;
        private readonly IBadgeService _badgeService;

        public KindoService(IKindoRepository kindoRepository, IReactionRepository reactionRepository, IFollowRepository followRepository, KindoDbContext context, IBadgeService badgeService)
        {
            _kindoRepository = kindoRepository;
            _reactionRepository = reactionRepository;
            _followRepository = followRepository;
            _context = context;
            _badgeService = badgeService;
        }

        public async Task<FeedViewModel> GetFeedAsync(int page, int pageSize, string? tagFilter, string? cityFilter, string? countryFilter, string? userNameFilter, string? currentUserId = null)
        {
            var kindos = await _kindoRepository.GetFeedAsync(page, pageSize, tagFilter, cityFilter, countryFilter, userNameFilter, currentUserId);
            var totalCount = await _kindoRepository.GetTotalCountAsync(tagFilter, cityFilter, countryFilter, userNameFilter, currentUserId);
            var kindoIds = kindos.Select(k => k.Id).ToList();
            var childCounts = await _kindoRepository.GetChildCountsBatchAsync(kindoIds);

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

            var vm = new FeedViewModel
            {
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                CurrentTagFilter = tagFilter,
                CurrentCityFilter = cityFilter,
                CurrentCountryFilter = countryFilter,
                CurrentUserNameFilter = userNameFilter,
                IsFollowingFeed = false
            };

            foreach (var k in kindos)
            {
                vm.Kindos.Add(await MapToViewModelAsync(
                    k,
                    currentUserId,
                    childCounts,
                    commentCounts,
                    plantedSeedCounts,
                    movedMeCounts,
                    willDoThisCounts,
                    savedKindoIds,
                    reactedSeedIds,
                    reactedMovedMeIds,
                    reactedWillDoThisIds));
            }

            return vm;
        }

        public async Task<FeedViewModel> GetFollowingFeedAsync(string userId, int page, int pageSize)
        {
            var kindos = await _kindoRepository.GetFollowingFeedAsync(userId, page, pageSize);
            var kindoIds = kindos.Select(k => k.Id).ToList();
            var childCounts = await _kindoRepository.GetChildCountsBatchAsync(kindoIds);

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

            var savedKindoIds = kindoIds.Count == 0
                ? new HashSet<int>()
                : (await _context.SavedKindos
                        .Where(sk => sk.UserId == userId && kindoIds.Contains(sk.KindoActId))
                        .Select(sk => sk.KindoActId)
                        .ToListAsync())
                    .ToHashSet();

            var reactedSeedIds = new HashSet<int>();
            var reactedMovedMeIds = new HashSet<int>();
            var reactedWillDoThisIds = new HashSet<int>();

            if (kindoIds.Count != 0)
            {
                var userReactions = await _context.Reactions
                    .Where(r => r.UserId == userId && kindoIds.Contains(r.KindoActId))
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

            var vm = new FeedViewModel
            {
                CurrentPage = page,
                TotalPages = 1,
                IsFollowingFeed = true
            };

            foreach (var k in kindos)
            {
                vm.Kindos.Add(await MapToViewModelAsync(
                    k,
                    userId,
                    childCounts,
                    commentCounts,
                    plantedSeedCounts,
                    movedMeCounts,
                    willDoThisCounts,
                    savedKindoIds,
                    reactedSeedIds,
                    reactedMovedMeIds,
                    reactedWillDoThisIds));
            }

            return vm;
        }

        public async Task<KindoViewModel?> GetKindoDetailsAsync(int id, string? currentUserId)
        {
            var kindo = await _kindoRepository.GetByIdWithDetailsAsync(id);
            if (kindo == null) return null;

            return await MapToViewModelAsync(kindo, currentUserId);
        }

        public async Task<KindoAct> CreateAsync(CreateKindoViewModel model, string userId)
        {
            Enum.TryParse<KindoVisibility>(model.Visibility, out var visibility);
            var kindo = new KindoAct
            {
                UserId = userId,
                Title = model.Title,
                Description = model.Description,
                IsAnonymous = model.IsAnonymous,
                Visibility = visibility,
                City = model.City,
                Country = model.Country,
                ParentKindoId = model.ParentKindoId,
                PostedAt = DateTime.UtcNow
            };

            await _kindoRepository.CreateAsync(kindo);
            if (!string.IsNullOrWhiteSpace(model.Tags))
            {
                var tagNames = model.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var tagName in tagNames)
                {
                    if (string.IsNullOrWhiteSpace(tagName)) continue;
                    var tag = await _kindoRepository.GetOrCreateTagAsync(tagName);
                    await _kindoRepository.AddKindoTagAsync(kindo.Id, tag.Id);
                }
            }
            await _badgeService.CheckAndAwardBadgesAsync(userId);

            return kindo;
        }

        public async Task DeleteAsync(int id, string userId)
        {
            var kindo = await _kindoRepository.GetByIdAsync(id);
            if (kindo != null && kindo.UserId == userId)
            {
                await _kindoRepository.DeleteAsync(kindo);
            }
        }

        public async Task<object> GetRippleChainTreeDataAsync(int rootKindoId)
        {
            var chain = await _kindoRepository.GetRippleChainAsync(rootKindoId);

            var nodes = chain.Select(k => new
            {
                id = k.Id,
                title = k.Title,
                user = k.IsAnonymous ? "Anonymous" : k.User?.DisplayName ?? "User",
                country = k.Country,
                depth = chain.FirstOrDefault(c => c.Id == k.Id)?.ParentKindoId == null ? 0 : 1 // simplified depth for brevity
            }).ToList();

            var links = chain.Where(k => k.ParentKindoId != null)
                .Select(k => new
                {
                    source = k.ParentKindoId,
                    target = k.Id
                }).ToList();

            return new { nodes, links };
        }

        private async Task<KindoViewModel> MapToViewModelAsync(
            KindoAct kindo,
            string? currentUserId,
            Dictionary<int, int>? precomputedChildCounts = null,
            Dictionary<int, int>? precomputedCommentCounts = null,
            Dictionary<int, int>? precomputedPlantedSeedCounts = null,
            Dictionary<int, int>? precomputedMovedMeCounts = null,
            Dictionary<int, int>? precomputedWillDoThisCounts = null,
            HashSet<int>? precomputedSavedKindoIds = null,
            HashSet<int>? reactedSeedIds = null,
            HashSet<int>? reactedMovedMeIds = null,
            HashSet<int>? reactedWillDoThisIds = null)
        {
            var vm = new KindoViewModel
            {
                Id = kindo.Id,
                Title = kindo.Title,
                Description = kindo.Description,
                MediaUrls = kindo.MediaUrls,
                IsAnonymous = kindo.IsAnonymous,
                City = kindo.City,
                Country = kindo.Country,
                PostedAt = kindo.PostedAt,
                ParentKindoId = kindo.ParentKindoId,
                ParentKindoTitle = kindo.ParentKindo?.Title,
                CommentCount = precomputedCommentCounts != null
                    ? precomputedCommentCounts.GetValueOrDefault(kindo.Id, 0)
                    : kindo.Comments?.Count ?? 0,
                ChildCount = precomputedChildCounts != null
                    ? precomputedChildCounts.GetValueOrDefault(kindo.Id, 0)
                    : await _kindoRepository.GetChildCountAsync(kindo.Id),
                RippleDepth = precomputedChildCounts != null
                    ? 0
                    : await _kindoRepository.GetRippleDepthAsync(kindo.Id),
                Tags = kindo.KindoTags?.Select(t => t.Tag.Name).ToList() ?? new List<string>(),

                Comments = kindo.Comments?.Select(c => new CommentViewModel
                {
                    Id = c.Id,
                    AuthorId = c.UserId,
                    AuthorName = c.User.DisplayName ?? "User",
                    AuthorAvatarUrl = c.User.AvatarUrl,
                    Text = c.Text,
                    CreatedAt = c.CreatedAt
                }).ToList() ?? new List<CommentViewModel>(),
                CurrentUserId = currentUserId,
                IsSavedByCurrentUser = precomputedSavedKindoIds != null && precomputedSavedKindoIds.Contains(kindo.Id),
                Visibility = kindo.Visibility.ToString()
            };

            if (!kindo.IsAnonymous && kindo.User != null)
            {
                vm.AuthorId = kindo.UserId;
                vm.AuthorName = kindo.User.DisplayName ?? "User";
                vm.AuthorAvatarUrl = kindo.User.AvatarUrl;
            }
            if (precomputedPlantedSeedCounts != null && precomputedMovedMeCounts != null && precomputedWillDoThisCounts != null)
            {
                vm.PlantedSeedCount = precomputedPlantedSeedCounts.GetValueOrDefault(kindo.Id, 0);
                vm.MovedMeCount = precomputedMovedMeCounts.GetValueOrDefault(kindo.Id, 0);
                vm.WillDoThisCount = precomputedWillDoThisCounts.GetValueOrDefault(kindo.Id, 0);

                if (!string.IsNullOrEmpty(currentUserId))
                {
                    vm.UserHasReactedPlantedSeed = reactedSeedIds != null && reactedSeedIds.Contains(kindo.Id);
                    vm.UserHasReactedMovedMe = reactedMovedMeIds != null && reactedMovedMeIds.Contains(kindo.Id);
                    vm.UserHasReactedWillDoThis = reactedWillDoThisIds != null && reactedWillDoThisIds.Contains(kindo.Id);
                }
            }
            else if (kindo.Reactions != null)
            {
                vm.PlantedSeedCount = kindo.Reactions.Count(r => r.Type == Models.Enums.ReactionType.PlantedSeed);
                vm.MovedMeCount = kindo.Reactions.Count(r => r.Type == Models.Enums.ReactionType.MovedMe);
                vm.WillDoThisCount = kindo.Reactions.Count(r => r.Type == Models.Enums.ReactionType.WillDoThis);

                if (!string.IsNullOrEmpty(currentUserId))
                {
                    vm.UserHasReactedPlantedSeed = kindo.Reactions.Any(r => r.UserId == currentUserId && r.Type == Models.Enums.ReactionType.PlantedSeed);
                    vm.UserHasReactedMovedMe = kindo.Reactions.Any(r => r.UserId == currentUserId && r.Type == Models.Enums.ReactionType.MovedMe);
                    vm.UserHasReactedWillDoThis = kindo.Reactions.Any(r => r.UserId == currentUserId && r.Type == Models.Enums.ReactionType.WillDoThis);
                }
            }
            else
            {
                var reactionCounts = await _reactionRepository.GetCountsAsync(kindo.Id);
                vm.PlantedSeedCount = reactionCounts.GetValueOrDefault(Models.Enums.ReactionType.PlantedSeed, 0);
                vm.MovedMeCount = reactionCounts.GetValueOrDefault(Models.Enums.ReactionType.MovedMe, 0);
                vm.WillDoThisCount = reactionCounts.GetValueOrDefault(Models.Enums.ReactionType.WillDoThis, 0);

                if (!string.IsNullOrEmpty(currentUserId))
                {
                    var userReactions = await _reactionRepository.GetUserReactionsAsync(currentUserId, kindo.Id);
                    vm.UserHasReactedPlantedSeed = userReactions.Contains(Models.Enums.ReactionType.PlantedSeed);
                    vm.UserHasReactedMovedMe = userReactions.Contains(Models.Enums.ReactionType.MovedMe);
                    vm.UserHasReactedWillDoThis = userReactions.Contains(Models.Enums.ReactionType.WillDoThis);
                }
            }

            if (!string.IsNullOrEmpty(currentUserId) && precomputedSavedKindoIds == null)
            {
                vm.IsSavedByCurrentUser = await _context.SavedKindos
                    .AnyAsync(sk => sk.UserId == currentUserId && sk.KindoActId == kindo.Id);
            }

            return vm;
        }

        public async Task<bool> ToggleSaveKindoAsync(int kindoActId, string userId)
        {
            var existing = await _context.SavedKindos
                .FirstOrDefaultAsync(sk => sk.UserId == userId && sk.KindoActId == kindoActId);

            if (existing != null)
            {
                _context.SavedKindos.Remove(existing);
                await _context.SaveChangesAsync();
                return false; // Unsaved
            }
            else
            {
                _context.SavedKindos.Add(new SavedKindo
                {
                    UserId = userId,
                    KindoActId = kindoActId,
                    SavedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();

                await _badgeService.CheckAndAwardBadgesAsync(userId);

                return true; // Saved
            }
        }

        public async Task<List<KindoViewModel>> GetSavedKindosAsync(string userId)
        {
            var savedRows = await _context.SavedKindos
                .AsNoTracking()
                .Where(sk => sk.UserId == userId)
                .Include(sk => sk.KindoAct)
                    .ThenInclude(k => k.User)
                .Include(sk => sk.KindoAct)
                    .ThenInclude(k => k.KindoTags)
                        .ThenInclude(kt => kt.Tag)
                .OrderByDescending(sk => sk.SavedAt)
                .ToListAsync();

            var kindos = savedRows.Select(sk => sk.KindoAct).Where(k => k != null).ToList();
            var kindoIds = kindos.Select(k => k.Id).ToList();

            var childCounts = await _kindoRepository.GetChildCountsBatchAsync(kindoIds);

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

            var savedKindoIds = kindoIds.ToHashSet();
            var reactedSeedIds = new HashSet<int>();
            var reactedMovedMeIds = new HashSet<int>();
            var reactedWillDoThisIds = new HashSet<int>();

            if (kindoIds.Count != 0)
            {
                var userReactions = await _context.Reactions
                    .Where(r => r.UserId == userId && kindoIds.Contains(r.KindoActId))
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

            var result = new List<KindoViewModel>();
            foreach (var sk in savedRows)
            {
                var kindo = sk.KindoAct;
                if (kindo == null) continue;

                var vm = await MapToViewModelAsync(
                    kindo,
                    userId,
                    childCounts,
                    commentCounts,
                    plantedSeedCounts,
                    movedMeCounts,
                    willDoThisCounts,
                    savedKindoIds,
                    reactedSeedIds,
                    reactedMovedMeIds,
                    reactedWillDoThisIds);

                result.Add(vm);
            }

            return result;
        }
    }
}
