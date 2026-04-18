using Kindo.Models;
using Kindo.Models.Enums;
using Kindo.Repositories;
using Kindo.ViewModels;

namespace Kindo.Services
{
    public class ReactionService : IReactionService
    {
        private readonly IReactionRepository _reactionRepository;

        public ReactionService(IReactionRepository reactionRepository)
        {
            _reactionRepository = reactionRepository;
        }

        public async Task<bool> ToggleReactionAsync(int kindoId, string userId, string reactionTypeStr)
        {
            if (!Enum.TryParse<ReactionType>(reactionTypeStr, true, out var rType))
            {
                return false;
            }

            var existing = await _reactionRepository.GetAsync(userId, kindoId, rType);
            
            if (existing != null)
            {
                await _reactionRepository.DeleteAsync(existing);
                return false; // Removed
            }
            else
            {
                await _reactionRepository.CreateAsync(new Reaction
                {
                    UserId = userId,
                    KindoActId = kindoId,
                    Type = rType,
                    CreatedAt = DateTime.UtcNow
                });
                return true; // Added
            }
        }

        public async Task<Dictionary<string, int>> GetReactionCountsAsync(int kindoId)
        {
            var counts = await _reactionRepository.GetCountsAsync(kindoId);
            return counts.ToDictionary(k => k.Key.ToString(), v => v.Value);
        }
    }
}
