using Kindo.Data;
using Kindo.Models;
using Microsoft.EntityFrameworkCore;

namespace Kindo.Services
{
    public class ChatService : IChatService
    {
        private readonly KindoDbContext _context;

        public ChatService(KindoDbContext context)
        {
            _context = context;
        }

        private async Task<Conversation> GetConversationForInboxAsync(int conversationId)
        {
            var convo = await _context.Conversations
                .AsNoTracking()
                .Include(c => c.Participants)
                    .ThenInclude(p => p.User)
                .FirstAsync(c => c.Id == conversationId);

            var lastMsg = await _context.Messages
                .AsNoTracking()
                .Where(m => m.ConversationId == conversationId)
                .OrderByDescending(m => m.SentAt)
                .FirstOrDefaultAsync();

            convo.Messages = lastMsg != null ? new List<Message> { lastMsg } : new List<Message>();
            return convo;
        }

        public async Task<Conversation> EnsureConversationExistsAsync(string initiatorId, string targetUserId)
        {
            var existingConversationId = await _context.Conversations
                .AsNoTracking()
                .Where(c => c.Participants.Any(p => p.UserId == initiatorId) &&
                            c.Participants.Any(p => p.UserId == targetUserId))
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (existingConversationId != 0)
            {
                return await GetConversationForInboxAsync(existingConversationId);
            }
            bool initiatorFollowsTarget = await _context.Follows.AnyAsync(f => f.FollowerUserId == initiatorId && f.FollowedUserId == targetUserId);
            bool targetFollowsInitiator = await _context.Follows.AnyAsync(f => f.FollowerUserId == targetUserId && f.FollowedUserId == initiatorId);
            
            int status = (initiatorFollowsTarget && targetFollowsInitiator) ? 1 : 0;

            var conversation = new Conversation
            {
                InitiatorId = initiatorId,
                Status = status,
                LastMessageAt = DateTime.UtcNow
            };

            conversation.Participants.Add(new ConversationParticipant { UserId = initiatorId });
            conversation.Participants.Add(new ConversationParticipant { UserId = targetUserId });

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();

            return await GetConversationForInboxAsync(conversation.Id);
        }

        public async Task<List<Conversation>> GetUserConversationsAsync(string userId)
        {
            var convos = await _context.Conversations
                .AsNoTracking()
                .Include(c => c.Participants)
                    .ThenInclude(p => p.User)
                .Where(c => c.Participants.Any(p => p.UserId == userId))
                .OrderByDescending(c => c.LastMessageAt)
                .ToListAsync();

            var convoIds = convos.Select(c => c.Id).ToList();
            if (convoIds.Count == 0) return convos;

            var lastMessages = await _context.Messages
                .AsNoTracking()
                .Where(m => convoIds.Contains(m.ConversationId))
                .GroupBy(m => m.ConversationId)
                .Select(g => g.OrderByDescending(m => m.SentAt).FirstOrDefault())
                .ToListAsync();

            var lastByConvoId = lastMessages
                .Where(m => m != null)
                .ToDictionary(m => m!.ConversationId, m => m!);

            foreach (var convo in convos)
            {
                convo.Messages = lastByConvoId.TryGetValue(convo.Id, out var last)
                    ? new List<Message> { last }
                    : new List<Message>();
            }

            return convos;
        }

        public async Task<bool> IsUserParticipantAsync(int conversationId, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return false;

            return await _context.ConversationParticipants
                .AnyAsync(p => p.ConversationId == conversationId && p.UserId == userId);
        }

        public async Task<List<Message>> GetConversationMessagesAsync(int conversationId, int skip, int take)
        {
            return await _context.Messages
                .AsNoTracking()
                .Include(m => m.Sender)
                .Where(m => m.ConversationId == conversationId)
                .OrderByDescending(m => m.SentAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task<Message> SendMessageAsync(int conversationId, string senderId, string content, MessageType type, string? attachmentUrl = null)
        {
            if (!await IsUserParticipantAsync(conversationId, senderId))
                throw new UnauthorizedAccessException("User is not a participant in this conversation.");

            var message = new Message
            {
                ConversationId = conversationId,
                SenderId = senderId,
                Content = content,
                Type = type,
                AttachmentUrl = attachmentUrl,
                SentAt = DateTime.UtcNow
            };

            _context.Messages.Add(message);

            var conversation = await _context.Conversations.FindAsync(conversationId);
            if (conversation != null)
            {
                conversation.LastMessageAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<List<int>> MarkMessagesAsReadAsync(int conversationId, string userId)
        {
            if (!await IsUserParticipantAsync(conversationId, userId))
                return new List<int>();

            var unreadMessages = await _context.Messages
                .Where(m => m.ConversationId == conversationId && m.SenderId != userId && !m.IsRead)
                .ToListAsync();

            var markedIds = new List<int>();
            if (unreadMessages.Any())
            {
                foreach (var msg in unreadMessages)
                {
                    msg.IsRead = true;
                    markedIds.Add(msg.Id);
                }
                await _context.SaveChangesAsync();
            }
            return markedIds;
        }

        public async Task<Message?> EditMessageAsync(int messageId, string userId, string newContent)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null || message.SenderId != userId || message.Type != MessageType.Text)
                return null;

            if (message.Content == "[deleted]")
                return null;

            if ((DateTime.UtcNow - message.SentAt).TotalMinutes > 5)
                return null; // Time expired

            message.Content = newContent;
            message.EditedAtUtc = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<bool> DeleteMessageAsync(int messageId, string userId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null || message.SenderId != userId)
                return false;

            if ((DateTime.UtcNow - message.SentAt).TotalMinutes > 5)
                return false; // Time expired
            message.Content = "[deleted]";
            message.AttachmentUrl = null;
            message.Type = MessageType.Text;
            message.EditedAtUtc = null;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
