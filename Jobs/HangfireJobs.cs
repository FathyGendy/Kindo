using Kindo.Services;

namespace Kindo.Jobs
{
    public class BadgeAwardingJob
    {
        private readonly IBadgeService _badgeService;

        public BadgeAwardingJob(IBadgeService badgeService)
        {
            _badgeService = badgeService;
        }
        public async Task CheckBadgesAsync(string userId)
        {
            await _badgeService.CheckAndAwardBadgesAsync(userId);
        }
    }

    public class ChallengeExpiryJob
    {
        private readonly IChallengeService _challengeService;

        public ChallengeExpiryJob(IChallengeService challengeService)
        {
            _challengeService = challengeService;
        }
        public async Task ExpireChallengesAsync()
        {
            await _challengeService.ExpireChallengesAsync();
        }
    }
}
