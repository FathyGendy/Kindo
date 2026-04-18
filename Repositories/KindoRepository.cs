using Kindo.Data;
using Kindo.Models;
using Microsoft.EntityFrameworkCore;

namespace Kindo.Repositories
{
    public class KindoRepository : IKindoRepository
    {
        private readonly KindoDbContext _context;

        public KindoRepository(KindoDbContext context)
        {
            _context = context;
        }

        public async Task<KindoAct?> GetByIdAsync(int id)
        {
            return await _context.Kindos.FindAsync(id);
        }

        public async Task<KindoAct?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Kindos
                .Include(k => k.User)
                .Include(k => k.KindoTags).ThenInclude(kt => kt.Tag)
                .Include(k => k.Reactions)
                .Include(k => k.Comments).ThenInclude(c => c.User)
                .Include(k => k.ParentKindo)
                .Include(k => k.ChildKindos)
                .FirstOrDefaultAsync(k => k.Id == id);
        }

        public async Task<List<KindoAct>> GetFeedAsync(int page, int pageSize, string? tagFilter, string? cityFilter, string? countryFilter, string? userNameFilter, string? currentUserId)
        {
            var query = _context.Kindos
                .Include(k => k.User)
                .Include(k => k.KindoTags).ThenInclude(kt => kt.Tag)
                .AsNoTracking()
                .AsQueryable();

            if (string.IsNullOrEmpty(currentUserId))
            {
                query = query.Where(k => k.Visibility == KindoVisibility.Public);
            }
            else
            {
                var followedUserIds = await _context.Follows
                    .Where(f => f.FollowerUserId == currentUserId)
                    .Select(f => f.FollowedUserId)
                    .ToListAsync();

                query = query.Where(k => 
                    k.Visibility == KindoVisibility.Public || 
                    (k.Visibility == KindoVisibility.OnlyMe && k.UserId == currentUserId) ||
                    (k.Visibility == KindoVisibility.FollowersOnly && (k.UserId == currentUserId || followedUserIds.Contains(k.UserId)))
                );
            }

            if (!string.IsNullOrEmpty(tagFilter))
            {
                var cleanTag = tagFilter.TrimStart('#').ToLower();
                query = query.Where(k => k.KindoTags.Any(kt => kt.Tag.Name.ToLower() == cleanTag));
            }

            if (!string.IsNullOrEmpty(cityFilter))
                query = query.Where(k => k.City == cityFilter);

            if (!string.IsNullOrEmpty(countryFilter))
                query = query.Where(k => k.Country == countryFilter);

            if (!string.IsNullOrEmpty(userNameFilter))
            {
                var lowerBound = userNameFilter.ToLower();
                query = query.Where(k =>
                    !k.IsAnonymous &&
                    ((k.User.DisplayName != null && k.User.DisplayName.ToLower().Contains(lowerBound)) ||
                    (k.User.UserName != null && k.User.UserName.ToLower().Contains(lowerBound)))
                );
            }

            return await query
                .OrderByDescending(k => k.PostedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<KindoAct>> GetFollowingFeedAsync(string userId, int page, int pageSize)
        {
            var followedUserIds = await _context.Follows
                .Where(f => f.FollowerUserId == userId)
                .Select(f => f.FollowedUserId)
                .ToListAsync();

            return await _context.Kindos
                .Include(k => k.User)
                .Include(k => k.KindoTags).ThenInclude(kt => kt.Tag)
                .AsNoTracking()
                .Where(k => followedUserIds.Contains(k.UserId))
                .OrderByDescending(k => k.PostedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<KindoAct>> GetByUserIdAsync(string userId, int page, int pageSize, string? currentUserId)
        {
            var query = _context.Kindos
                .Include(k => k.User)
                .Include(k => k.KindoTags).ThenInclude(kt => kt.Tag)
                .Where(k => k.UserId == userId)
                .AsNoTracking()
                .AsQueryable();

            if (userId != currentUserId) // If not viewing own profile
            {
                query = query.Where(k => !k.IsAnonymous);

                if (string.IsNullOrEmpty(currentUserId))
                {
                    query = query.Where(k => k.Visibility == KindoVisibility.Public);
                }
                else
                {
                    var isFollowing = await _context.Follows
                        .AnyAsync(f => f.FollowerUserId == currentUserId && f.FollowedUserId == userId);

                    query = query.Where(k => 
                        k.Visibility == KindoVisibility.Public || 
                        (k.Visibility == KindoVisibility.FollowersOnly && isFollowing)
                    );
                }
            }

            return await query
                .OrderByDescending(k => k.PostedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>
        /// Uses a recursive CTE to get the full ripple chain starting from a given kindo,
        /// traversing both upward (to the root) and downward (to all descendants).
        /// </summary>
        public async Task<List<KindoAct>> GetRippleChainAsync(int kindoId)
        {
            var rootId = await GetRootKindoIdAsync(kindoId);
            var sql = @"
                WITH RippleChain AS (
                    SELECT Id, ParentKindoId, 0 AS Depth
                    FROM Kindos
                    WHERE Id = {0}
                    UNION ALL
                    SELECT k.Id, k.ParentKindoId, rc.Depth + 1
                    FROM Kindos k
                    INNER JOIN RippleChain rc ON k.ParentKindoId = rc.Id
                )
                SELECT Id FROM RippleChain";

            var chainIds = await _context.Database
                .SqlQueryRaw<int>(sql, rootId)
                .ToListAsync();

            return await _context.Kindos
                .Include(k => k.User)
                .Include(k => k.KindoTags).ThenInclude(kt => kt.Tag)
                .Where(k => chainIds.Contains(k.Id))
                .ToListAsync();
        }

        private async Task<int> GetRootKindoIdAsync(int kindoId)
        {
            var sql = @"
                WITH AncestorChain AS (
                    SELECT Id, ParentKindoId
                    FROM Kindos
                    WHERE Id = {0}
                    UNION ALL
                    SELECT k.Id, k.ParentKindoId
                    FROM Kindos k
                    INNER JOIN AncestorChain ac ON k.Id = ac.ParentKindoId
                )
                SELECT TOP 1 Id FROM AncestorChain WHERE ParentKindoId IS NULL";

            var rootIds = await _context.Database
                .SqlQueryRaw<int>(sql, kindoId)
                .ToListAsync();

            return rootIds.FirstOrDefault();
        }

        public async Task<int> GetRippleDepthAsync(int kindoId)
        {
            var sql = @"
                WITH DescendantChain AS (
                    SELECT Id, ParentKindoId, 0 AS Depth
                    FROM Kindos
                    WHERE Id = {0}
                    UNION ALL
                    SELECT k.Id, k.ParentKindoId, dc.Depth + 1
                    FROM Kindos k
                    INNER JOIN DescendantChain dc ON k.ParentKindoId = dc.Id
                )
                SELECT MAX(Depth) FROM DescendantChain";

            var result = await _context.Database
                .SqlQueryRaw<int>(sql, kindoId)
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<List<string>> GetRippleCountriesAsync(int kindoId)
        {
            var chain = await GetRippleChainAsync(kindoId);
            return chain
                .Where(k => !string.IsNullOrEmpty(k.Country))
                .Select(k => k.Country!)
                .Distinct()
                .ToList();
        }

        public async Task<int> GetTotalCountAsync(string? tagFilter, string? cityFilter, string? countryFilter, string? userNameFilter, string? currentUserId)
        {
            var query = _context.Kindos.AsQueryable();
            if (string.IsNullOrEmpty(currentUserId))
            {
                query = query.Where(k => k.Visibility == KindoVisibility.Public);
            }
            else
            {
                var followedUserIds = await _context.Follows
                    .Where(f => f.FollowerUserId == currentUserId)
                    .Select(f => f.FollowedUserId)
                    .ToListAsync();

                query = query.Where(k =>
                    k.Visibility == KindoVisibility.Public ||
                    (k.Visibility == KindoVisibility.OnlyMe && k.UserId == currentUserId) ||
                    (k.Visibility == KindoVisibility.FollowersOnly && (k.UserId == currentUserId || followedUserIds.Contains(k.UserId)))
                );
            }

            if (!string.IsNullOrEmpty(tagFilter))
            {
                var cleanTag = tagFilter.TrimStart('#').ToLower();
                query = query.Where(k => k.KindoTags.Any(kt => kt.Tag.Name.ToLower() == cleanTag));
            }

            if (!string.IsNullOrEmpty(cityFilter))
                query = query.Where(k => k.City == cityFilter);

            if (!string.IsNullOrEmpty(countryFilter))
                query = query.Where(k => k.Country == countryFilter);

            if (!string.IsNullOrEmpty(userNameFilter))
            {
                var lowerBound = userNameFilter.ToLower();
                query = query.Where(k =>
                    !k.IsAnonymous &&
                    ((k.User.DisplayName != null && k.User.DisplayName.ToLower().Contains(lowerBound)) ||
                    (k.User.UserName != null && k.User.UserName.ToLower().Contains(lowerBound)))
                );
            }

            return await query.CountAsync();
        }

        public async Task<int> GetUserKindoCountAsync(string userId)
        {
            return await _context.Kindos.CountAsync(k => k.UserId == userId);
        }

        public async Task<int> GetConsecutiveDaysAsync(string userId)
        {
            var dates = await _context.Kindos
                .Where(k => k.UserId == userId)
                .Select(k => k.PostedAt.Date)
                .Distinct()
                .OrderByDescending(d => d)
                .ToListAsync();

            if (!dates.Any()) return 0;

            int streak = 1;
            for (int i = 0; i < dates.Count - 1; i++)
            {
                if ((dates[i] - dates[i + 1]).Days == 1)
                    streak++;
                else
                    break;
            }

            return streak;
        }

        public async Task<int> GetChildCountAsync(int kindoId)
        {
            return await _context.Kindos.CountAsync(k => k.ParentKindoId == kindoId);
        }

        /// <summary>
        /// Batch-load child counts for multiple kindos in a single DB query.
        /// Returns a dictionary of KindoId -> ChildCount.
        /// </summary>
        public async Task<Dictionary<int, int>> GetChildCountsBatchAsync(IEnumerable<int> kindoIds)
        {
            var ids = kindoIds.ToList();
            return await _context.Kindos
                .Where(k => k.ParentKindoId != null && ids.Contains(k.ParentKindoId.Value))
                .GroupBy(k => k.ParentKindoId!.Value)
                .Select(g => new { ParentId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ParentId, x => x.Count);
        }

        public async Task<List<KindoAct>> GetSavedKindosAsync(string userId)
        {
            return await _context.SavedKindos
                .Where(sk => sk.UserId == userId)
                .Select(sk => sk.KindoAct)
                .ToListAsync();
        }

        public async Task<KindoAct> CreateAsync(KindoAct kindo)
        {
            _context.Kindos.Add(kindo);
            await _context.SaveChangesAsync();
            return kindo;
        }

        public async Task DeleteAsync(KindoAct kindo)
        {
            var children = await _context.Kindos.Where(k => k.ParentKindoId == kindo.Id).ToListAsync();
            foreach (var child in children)
            {
                child.ParentKindoId = null;
            }
            var tags = _context.Set<KindoTag>().Where(kt => kt.KindoActId == kindo.Id);
            _context.Set<KindoTag>().RemoveRange(tags);
            var reactions = _context.Reactions.Where(r => r.KindoActId == kindo.Id);
            _context.Reactions.RemoveRange(reactions);
            var comments = _context.Comments.Where(c => c.KindoActId == kindo.Id);
            _context.Comments.RemoveRange(comments);
            var completions = _context.Set<ChallengeCompletion>().Where(cc => cc.KindoActId == kindo.Id);
            _context.Set<ChallengeCompletion>().RemoveRange(completions);
            var savedKindos = _context.SavedKindos.Where(sk => sk.KindoActId == kindo.Id);
            _context.SavedKindos.RemoveRange(savedKindos);
            _context.Kindos.Remove(kindo); 
            await _context.SaveChangesAsync();
        }

        public async Task<Tag> GetOrCreateTagAsync(string tagName)
        {
            var normalizedName = tagName.Trim().TrimStart('#');
            var existing = await _context.Tags
                .FirstOrDefaultAsync(t => t.Name.ToLower() == normalizedName.ToLower());
            
            if (existing != null) return existing;

            var tag = new Tag { Name = normalizedName };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return tag;
        }

        public async Task AddKindoTagAsync(int kindoActId, int tagId)
        {
            var exists = await _context.KindoTags
                .AnyAsync(kt => kt.KindoActId == kindoActId && kt.TagId == tagId);
            
            if (!exists)
            {
                _context.KindoTags.Add(new KindoTag { KindoActId = kindoActId, TagId = tagId });
                await _context.SaveChangesAsync();
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
