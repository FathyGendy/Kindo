using Kindo.Data;
using Kindo.Models;
using Kindo.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Kindo.Repositories
{
    public class ReactionRepository : IReactionRepository
    {
        private readonly KindoDbContext _context;
        public ReactionRepository(KindoDbContext context) => _context = context;

        public async Task<Reaction?> GetAsync(string userId, int kindoActId, ReactionType type)
            => await _context.Reactions.FirstOrDefaultAsync(r => r.UserId == userId && r.KindoActId == kindoActId && r.Type == type);

        public async Task<List<Reaction>> GetByKindoIdAsync(int kindoActId)
            => await _context.Reactions.Include(r => r.User).Where(r => r.KindoActId == kindoActId).ToListAsync();

        public async Task<Dictionary<ReactionType, int>> GetCountsAsync(int kindoActId)
            => await _context.Reactions
                .Where(r => r.KindoActId == kindoActId)
                .GroupBy(r => r.Type)
                .ToDictionaryAsync(g => g.Key, g => g.Count());

        public async Task<List<ReactionType>> GetUserReactionsAsync(string userId, int kindoActId)
            => await _context.Reactions
                .Where(r => r.UserId == userId && r.KindoActId == kindoActId)
                .Select(r => r.Type)
                .ToListAsync();

        public async Task<Reaction> CreateAsync(Reaction reaction)
        {
            _context.Reactions.Add(reaction);
            await _context.SaveChangesAsync();
            return reaction;
        }

        public async Task DeleteAsync(Reaction reaction)
        {
            _context.Reactions.Remove(reaction);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class CommentRepository : ICommentRepository
    {
        private readonly KindoDbContext _context;
        public CommentRepository(KindoDbContext context) => _context = context;

        public async Task<List<Comment>> GetByKindoIdAsync(int kindoActId, int page, int pageSize)
            => await _context.Comments
                .Include(c => c.User)
                .Where(c => c.KindoActId == kindoActId)
                .OrderBy(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public async Task<int> GetCountAsync(int kindoActId)
            => await _context.Comments.CountAsync(c => c.KindoActId == kindoActId);

        public async Task<Comment> CreateAsync(Comment comment)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class ReportRepository : IReportRepository
    {
        private readonly KindoDbContext _context;
        public ReportRepository(KindoDbContext context) => _context = context;

        public async Task<Report> CreateAsync(Report report)
        {
            _context.Reports.Add(report);
            await _context.SaveChangesAsync();
            return report;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class ChallengeRepository : IChallengeRepository
    {
        private readonly KindoDbContext _context;
        public ChallengeRepository(KindoDbContext context) => _context = context;

        public async Task<Challenge?> GetByIdAsync(int id)
            => await _context.Challenges.FindAsync(id);

        public async Task<Challenge?> GetByIdWithDetailsAsync(int id)
            => await _context.Challenges
                .Include(c => c.Creator)
                .Include(c => c.Participants).ThenInclude(p => p.User)
                .Include(c => c.Completions).ThenInclude(cc => cc.User)
                .Include(c => c.Completions).ThenInclude(cc => cc.KindoAct)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<List<Challenge>> GetActiveAsync(int page, int pageSize)
            => await _context.Challenges
                .Include(c => c.Creator)
                .Include(c => c.Participants)
                .Include(c => c.Completions)
                .Where(c => !c.IsExpired && c.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public async Task<List<Challenge>> GetByUserAsync(string userId)
            => await _context.Challenges
                .Include(c => c.Creator)
                .Include(c => c.Participants)
                .Include(c => c.Completions)
                .Where(c => c.CreatorUserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

        public async Task<List<Challenge>> GetExpiredUnmarkedAsync()
            => await _context.Challenges
                .Where(c => !c.IsExpired && c.ExpiresAt <= DateTime.UtcNow)
                .ToListAsync();

        public async Task<bool> IsParticipantAsync(string userId, int challengeId)
            => await _context.ChallengeParticipants.AnyAsync(cp => cp.UserId == userId && cp.ChallengeId == challengeId);

        public async Task<bool> HasCompletedAsync(string userId, int challengeId)
            => await _context.ChallengeCompletions.AnyAsync(cc => cc.UserId == userId && cc.ChallengeId == challengeId);

        public async Task<Challenge> CreateAsync(Challenge challenge)
        {
            _context.Challenges.Add(challenge);
            await _context.SaveChangesAsync();
            return challenge;
        }

        public async Task<ChallengeParticipant> AddParticipantAsync(ChallengeParticipant participant)
        {
            _context.ChallengeParticipants.Add(participant);
            await _context.SaveChangesAsync();
            return participant;
        }

        public async Task<ChallengeCompletion> AddCompletionAsync(ChallengeCompletion completion)
        {
            _context.ChallengeCompletions.Add(completion);
            await _context.SaveChangesAsync();
            return completion;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class BadgeRepository : IBadgeRepository
    {
        private readonly KindoDbContext _context;
        public BadgeRepository(KindoDbContext context) => _context = context;

        public async Task<List<Badge>> GetAllAsync()
            => await _context.Badges.ToListAsync();

        public async Task<Badge?> GetByKeyAsync(string key)
            => await _context.Badges.FirstOrDefaultAsync(b => b.Key == key);

        public async Task<List<UserBadge>> GetUserBadgesAsync(string userId)
            => await _context.UserBadges.Include(ub => ub.Badge).Where(ub => ub.UserId == userId).ToListAsync();

        public async Task<bool> HasBadgeAsync(string userId, string badgeKey)
            => await _context.UserBadges.AnyAsync(ub => ub.UserId == userId && ub.Badge.Key == badgeKey);

        public async Task<UserBadge> AwardBadgeAsync(UserBadge userBadge)
        {
            _context.UserBadges.Add(userBadge);
            await _context.SaveChangesAsync();
            return userBadge;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class FollowRepository : IFollowRepository
    {
        private readonly KindoDbContext _context;
        public FollowRepository(KindoDbContext context) => _context = context;

        public async Task<Follow?> GetAsync(string followerUserId, string followedUserId)
            => await _context.Follows.FirstOrDefaultAsync(f => f.FollowerUserId == followerUserId && f.FollowedUserId == followedUserId);

        public async Task<int> GetFollowerCountAsync(string userId)
            => await _context.Follows.CountAsync(f => f.FollowedUserId == userId);

        public async Task<int> GetFollowingCountAsync(string userId)
            => await _context.Follows.CountAsync(f => f.FollowerUserId == userId);

        public async Task<List<Follow>> GetFollowersAsync(string userId)
            => await _context.Follows.Include(f => f.Follower).Where(f => f.FollowedUserId == userId).ToListAsync();

        public async Task<List<Follow>> GetFollowingAsync(string userId)
            => await _context.Follows.Include(f => f.Followed).Where(f => f.FollowerUserId == userId).ToListAsync();

        public async Task<bool> IsFollowingAsync(string followerUserId, string followedUserId)
            => await _context.Follows.AnyAsync(f => f.FollowerUserId == followerUserId && f.FollowedUserId == followedUserId);

        public async Task<Follow> CreateAsync(Follow follow)
        {
            _context.Follows.Add(follow);
            await _context.SaveChangesAsync();
            return follow;
        }

        public async Task DeleteAsync(Follow follow)
        {
            _context.Follows.Remove(follow);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class NotificationRepository : INotificationRepository
    {
        private readonly KindoDbContext _context;
        public NotificationRepository(KindoDbContext context) => _context = context;

        public async Task<List<Notification>> GetByUserIdAsync(string userId, int page, int pageSize)
            => await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public async Task<int> GetUnreadCountAsync(string userId)
            => await _context.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

        public async Task<Notification> CreateAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return notification;
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            var unread = await _context.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
            foreach (var n in unread) n.IsRead = true;
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }

    public class ImpactMapRepository : IImpactMapRepository
    {
        private readonly KindoDbContext _context;
        public ImpactMapRepository(KindoDbContext context) => _context = context;

        public async Task<List<LocationData>> GetUserImpactLocationsAsync(string userId)
        {
            return await _context.Kindos
                .Where(k => k.UserId == userId && k.City != null && k.Country != null)
                .GroupBy(k => new { k.City, k.Country })
                .Select(g => new LocationData
                {
                    City = g.Key.City,
                    Country = g.Key.Country,
                    Count = g.Count()
                })
                .ToListAsync();
        }

        public async Task<List<LocationData>> GetGlobalLocationsAsync()
        {
            return await _context.Kindos
                .Where(k => k.City != null && k.Country != null)
                .GroupBy(k => new { k.City, k.Country })
                .Select(g => new LocationData
                {
                    City = g.Key.City,
                    Country = g.Key.Country,
                    Count = g.Count()
                })
                .ToListAsync();
        }
    }
}
