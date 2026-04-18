using Kindo.Models;
using Kindo.Repositories;
using Kindo.ViewModels;

namespace Kindo.Services
{
    public class ChallengeService : IChallengeService
    {
        private readonly IChallengeRepository _challengeRepository;
        private readonly IKindoRepository _kindoRepository;

        public ChallengeService(IChallengeRepository challengeRepository, IKindoRepository kindoRepository)
        {
            _challengeRepository = challengeRepository;
            _kindoRepository = kindoRepository;
        }

        public async Task<List<ChallengeViewModel>> GetActiveChallengesAsync(int page, int pageSize, string? currentUserId)
        {
            var challenges = await _challengeRepository.GetActiveAsync(page, pageSize);
            var vms = new List<ChallengeViewModel>();
            
            foreach(var c in challenges)
            {
                vms.Add(await MapToViewModelAsync(c, currentUserId));
            }
            return vms;
        }

        public async Task<ChallengeViewModel?> GetChallengeDetailsAsync(int id, string? currentUserId)
        {
            var challenge = await _challengeRepository.GetByIdWithDetailsAsync(id);
            if (challenge == null) return null;

            return await MapToViewModelAsync(challenge, currentUserId);
        }

        public async Task<Challenge> CreateAsync(CreateChallengeViewModel model, string userId)
        {
            var challenge = new Challenge
            {
                CreatorUserId = userId,
                Title = model.Title,
                Description = model.Description,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(model.DurationDays)
            };

            return await _challengeRepository.CreateAsync(challenge);
        }

        public async Task<bool> AcceptChallengeAsync(int challengeId, string userId)
        {
            var exists = await _challengeRepository.IsParticipantAsync(userId, challengeId);
            if (exists) return false;

            await _challengeRepository.AddParticipantAsync(new ChallengeParticipant
            {
                ChallengeId = challengeId,
                UserId = userId,
                JoinedAt = DateTime.UtcNow
            });

            return true;
        }

        public async Task<bool> CompleteChallengeAsync(int challengeId, string userId, int proofKindoId)
        {
            var hasCompleted = await _challengeRepository.HasCompletedAsync(userId, challengeId);
            if (hasCompleted) return false;

            var isParticipant = await _challengeRepository.IsParticipantAsync(userId, challengeId);
            if (!isParticipant) return false;

            var proof = await _kindoRepository.GetByIdAsync(proofKindoId);
            if (proof == null) return false;
            if (!string.Equals(proof.UserId, userId, StringComparison.Ordinal)) return false;

            await _challengeRepository.AddCompletionAsync(new ChallengeCompletion
            {
                ChallengeId = challengeId,
                UserId = userId,
                KindoActId = proofKindoId,
                CompletedAt = DateTime.UtcNow
            });

            return true;
        }

        public async Task ExpireChallengesAsync()
        {
            var expired = await _challengeRepository.GetExpiredUnmarkedAsync();
            foreach(var c in expired)
            {
                c.IsExpired = true;
            }
            await _challengeRepository.SaveChangesAsync();
        }

        private Task<ChallengeViewModel> MapToViewModelAsync(Challenge challenge, string? currentUserId)
        {
            var vm = new ChallengeViewModel
            {
                Id = challenge.Id,
                Title = challenge.Title,
                Description = challenge.Description,
                CreatorId = challenge.CreatorUserId,
                CreatorName = challenge.Creator?.DisplayName ?? "Unknown",
                CreatedAt = challenge.CreatedAt,
                ExpiresAt = challenge.ExpiresAt,
                IsExpired = challenge.IsExpired,
                ParticipantCount = challenge.Participants?.Count ?? 0,
                CompletionCount = challenge.Completions?.Count ?? 0,
                RecentCompleterAvatars = challenge.Completions?
                    .OrderByDescending(c => c.CompletedAt)
                    .Take(5)
                    .Select(c => c.User?.AvatarUrl ?? "")
                    .Where(u => !string.IsNullOrEmpty(u))
                    .ToList() ?? new List<string>()
            };

            if (!string.IsNullOrEmpty(currentUserId))
            {
                vm.UserIsParticipating = challenge.Participants?.Any(p => p.UserId == currentUserId) ?? false;
                vm.UserHasCompleted = challenge.Completions?.Any(c => c.UserId == currentUserId) ?? false;
            }

            return Task.FromResult(vm);
        }
    }
}
