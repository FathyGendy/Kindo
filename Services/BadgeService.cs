using Kindo.Models;
using Kindo.Repositories;

namespace Kindo.Services
{
    public class BadgeService : IBadgeService
    {
        private readonly IBadgeRepository _badgeRepository;
        private readonly IKindoRepository _kindoRepository;
        private readonly IFollowRepository _followRepository;
        private readonly IChallengeRepository _challengeRepository;

        public BadgeService(
            IBadgeRepository badgeRepository,
            IKindoRepository kindoRepository,
            IFollowRepository followRepository,
            IChallengeRepository challengeRepository)
        {
            _badgeRepository = badgeRepository;
            _kindoRepository = kindoRepository;
            _followRepository = followRepository;
            _challengeRepository = challengeRepository;
        }

        public async Task CheckAndAwardBadgesAsync(string userId)
        {
            var count = await _kindoRepository.GetUserKindoCountAsync(userId);
            if (count >= 1 && !await HasBadgeAsync(userId, "first_kindo"))
            {
                await AwardBadgeAsync(userId, "first_kindo");
            }
            if (count >= 10 && !await HasBadgeAsync(userId, "active_ripple"))
            {
                await AwardBadgeAsync(userId, "active_ripple");
            }
            if (count >= 50 && !await HasBadgeAsync(userId, "ripple_master"))
            {
                await AwardBadgeAsync(userId, "ripple_master");
            }
            if (count >= 100 && !await HasBadgeAsync(userId, "ocean_of_kindness"))
            {
                await AwardBadgeAsync(userId, "ocean_of_kindness");
            }

            var streak = await _kindoRepository.GetConsecutiveDaysAsync(userId);
            if (streak >= 7 && !await HasBadgeAsync(userId, "streak_7"))
            {
                await AwardBadgeAsync(userId, "streak_7");
            }
            if (streak >= 30 && !await HasBadgeAsync(userId, "streak_30"))
            {
                await AwardBadgeAsync(userId, "streak_30");
            }

            var followers = await _followRepository.GetFollowerCountAsync(userId);
            if (followers >= 1 && !await HasBadgeAsync(userId, "getting_noticed"))
            {
                await AwardBadgeAsync(userId, "getting_noticed");
            }
            if (followers >= 10 && !await HasBadgeAsync(userId, "influencer_for_good"))
            {
                await AwardBadgeAsync(userId, "influencer_for_good");
            }
            if (followers >= 50 && !await HasBadgeAsync(userId, "community_builder"))
            {
                await AwardBadgeAsync(userId, "community_builder");
            }

            var createdChallenges = await _challengeRepository.GetByUserAsync(userId);
            if (createdChallenges.Any() && !await HasBadgeAsync(userId, "challenger"))
            {
                await AwardBadgeAsync(userId, "challenger");
            }

            var savedCount = (await _kindoRepository.GetSavedKindosAsync(userId)).Count();
            if (savedCount >= 1 && !await HasBadgeAsync(userId, "bookworm"))
            {
                await AwardBadgeAsync(userId, "bookworm");
            }
        }

        private async Task<bool> HasBadgeAsync(string userId, string key)
        {
            return await _badgeRepository.HasBadgeAsync(userId, key);
        }

        private async Task AwardBadgeAsync(string userId, string key)
        {
            var badge = await _badgeRepository.GetByKeyAsync(key);
            if (badge != null)
            {
                await _badgeRepository.AwardBadgeAsync(new UserBadge
                {
                    UserId = userId,
                    BadgeId = badge.Id,
                    EarnedAt = DateTime.UtcNow
                });
            }
        }
    }
}
