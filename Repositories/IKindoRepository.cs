using Kindo.Models;

namespace Kindo.Repositories
{
    public interface IKindoRepository
    {
        Task<KindoAct?> GetByIdAsync(int id);
        Task<KindoAct?> GetByIdWithDetailsAsync(int id);
        Task<List<KindoAct>> GetFeedAsync(int page, int pageSize, string? tagFilter, string? cityFilter, string? countryFilter, string? userNameFilter, string? currentUserId);
        Task<List<KindoAct>> GetFollowingFeedAsync(string userId, int page, int pageSize);
        Task<List<KindoAct>> GetByUserIdAsync(string userId, int page, int pageSize, string? currentUserId);
        Task<List<KindoAct>> GetRippleChainAsync(int kindoId);
        Task<int> GetRippleDepthAsync(int kindoId);
        Task<List<string>> GetRippleCountriesAsync(int kindoId);
        Task<int> GetTotalCountAsync(string? tagFilter, string? cityFilter, string? countryFilter, string? userNameFilter, string? currentUserId);
        Task<int> GetUserKindoCountAsync(string userId);
        Task<int> GetConsecutiveDaysAsync(string userId);
        Task<int> GetChildCountAsync(int kindoId);
        Task<Dictionary<int, int>> GetChildCountsBatchAsync(IEnumerable<int> kindoIds);
        Task<List<KindoAct>> GetSavedKindosAsync(string userId);
        Task<KindoAct> CreateAsync(KindoAct kindo);
        Task DeleteAsync(KindoAct kindo);
        Task<Tag> GetOrCreateTagAsync(string tagName);
        Task AddKindoTagAsync(int kindoActId, int tagId);
        Task SaveChangesAsync();
    }
}
