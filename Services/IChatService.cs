using Kindo.Models;

namespace Kindo.Services
{
    public interface IChatService
    {
        Task<Conversation> EnsureConversationExistsAsync(string initiatorId, string targetUserId);
        Task<List<Conversation>> GetUserConversationsAsync(string userId);
        Task<bool> IsUserParticipantAsync(int conversationId, string userId);
        Task<List<Message>> GetConversationMessagesAsync(int conversationId, int skip, int take);
        Task<Message> SendMessageAsync(int conversationId, string senderId, string content, MessageType type, string? attachmentUrl = null);
        Task<List<int>> MarkMessagesAsReadAsync(int conversationId, string userId);
        Task<Message?> EditMessageAsync(int messageId, string userId, string newContent);
        Task<bool> DeleteMessageAsync(int messageId, string userId);
    }
}
