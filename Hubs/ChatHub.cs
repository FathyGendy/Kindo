using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;
using Kindo.Models;
using Kindo.Data;
using Microsoft.EntityFrameworkCore;

namespace Kindo.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly KindoDbContext _db;

        public ChatHub(UserManager<ApplicationUser> userManager, KindoDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        private async Task<bool> AreUsersInConversationAsync(int conversationId, string userA, string userB)
        {
            if (conversationId <= 0) return false;
            if (string.IsNullOrWhiteSpace(userA) || string.IsNullOrWhiteSpace(userB)) return false;

            var count = await _db.ConversationParticipants
                .Where(p => p.ConversationId == conversationId && (p.UserId == userA || p.UserId == userB))
                .Select(p => p.UserId)
                .Distinct()
                .CountAsync();

            return count == 2;
        }

        private async Task<bool> HasConversationAsync(string userA, string userB)
        {
            if (string.IsNullOrWhiteSpace(userA) || string.IsNullOrWhiteSpace(userB)) return false;

            return await _db.Conversations.AnyAsync(c =>
                c.Participants.Any(p => p.UserId == userA) &&
                c.Participants.Any(p => p.UserId == userB));
        }

        private static readonly ConcurrentDictionary<string, int> _onlineUsers = new();

        private static readonly ConcurrentDictionary<string, DateTime> _lastSeenUtc = new();

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            if (userId != null)
            {
                var isNewUserOnline = !_onlineUsers.ContainsKey(userId);
                _onlineUsers.AddOrUpdate(userId, 1, (_, count) => count + 1);

                if (isNewUserOnline)
                {
                    await Clients.All.SendAsync("UserOnlineStatusChanged", userId, true, (string?)null);
                }
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier;
            if (userId != null)
            {
                if (_onlineUsers.TryGetValue(userId, out int currentCount))
                {
                    if (currentCount <= 1)
                    {
                        _onlineUsers.TryRemove(userId, out _);

                        var lastSeenUtc = DateTime.UtcNow;
                        _lastSeenUtc.AddOrUpdate(userId, lastSeenUtc, (_, __) => lastSeenUtc);

                        if (!string.IsNullOrWhiteSpace(userId))
                        {
                            var u = await _userManager.FindByIdAsync(userId);
                            if (u != null)
                            {
                                u.LastSeenAtUtc = lastSeenUtc;
                                await _userManager.UpdateAsync(u);
                            }
                        }

                        await Clients.All.SendAsync("UserOnlineStatusChanged", userId, false, lastSeenUtc.ToString("o"));
                    }
                    else
                    {
                        _onlineUsers.TryUpdate(userId, currentCount - 1, currentCount);
                    }
                }
            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task NotifyNewMessage(string receiverId, int conversationId, int messageId, string content, string type, string? attachmentUrl)
        {
            var senderId = Context.UserIdentifier;

            if (string.IsNullOrWhiteSpace(senderId)) return;
            if (!await AreUsersInConversationAsync(conversationId, senderId, receiverId)) return;

            var message = await _db.Messages
                .Include(m => m.Sender)
                .FirstOrDefaultAsync(m => m.Id == messageId && m.ConversationId == conversationId);

            if (message == null) return;
            if (!string.Equals(message.SenderId, senderId, StringComparison.Ordinal)) return;

            await Clients.User(receiverId).SendAsync(
                "ReceiveMessage",
                conversationId,
                messageId,
                message.Content,
                message.Type.ToString(),
                message.AttachmentUrl,
                senderId,
                message.Sender?.DisplayName,
                message.Sender?.AvatarUrl
            );
        }

        public async Task MessagesRead(string senderId, int conversationId, IEnumerable<int> messageIds)
        {
            var callerId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(callerId)) return;
            if (!await AreUsersInConversationAsync(conversationId, callerId, senderId)) return;

            await Clients.User(senderId).SendAsync("MessagesMarkedAsRead", conversationId, messageIds);
        }

        public async Task NotifyMessageEdited(string receiverId, int messageId, string newContent)
        {
            var senderId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(senderId)) return;

            var message = await _db.Messages.FirstOrDefaultAsync(m => m.Id == messageId);
            if (message == null) return;
            if (!string.Equals(message.SenderId, senderId, StringComparison.Ordinal)) return;
            if (!await AreUsersInConversationAsync(message.ConversationId, senderId, receiverId)) return;

            await Clients.User(receiverId).SendAsync("MessageEdited", messageId, message.Content);
        }

        public async Task NotifyMessageDeleted(string receiverId, int messageId)
        {
            var senderId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(senderId)) return;

            var message = await _db.Messages.FirstOrDefaultAsync(m => m.Id == messageId);
            if (message == null) return;
            if (!string.Equals(message.SenderId, senderId, StringComparison.Ordinal)) return;
            if (!await AreUsersInConversationAsync(message.ConversationId, senderId, receiverId)) return;

            await Clients.User(receiverId).SendAsync("MessageDeleted", messageId);
        }

        public async Task SendTypingIndicator(string receiverId, int conversationId)
        {
            var senderId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(senderId)) return;
            if (!await AreUsersInConversationAsync(conversationId, senderId, receiverId)) return;

            await Clients.User(receiverId).SendAsync("UserTyping", conversationId, senderId);
        }

        public List<string> GetOnlineUsers()
        {
            return _onlineUsers.Keys.ToList();
        }

        public async Task<object> GetUserStatus(string userId)
        {
            var isOnline = !string.IsNullOrWhiteSpace(userId) && _onlineUsers.ContainsKey(userId);

            string? lastSeenIso = null;

            if (!isOnline && !string.IsNullOrWhiteSpace(userId))
            {
                if (_lastSeenUtc.TryGetValue(userId, out var lastSeenUtcCached))
                {
                    lastSeenIso = lastSeenUtcCached.ToString("o");
                }
                else
                {
                    var u = await _userManager.FindByIdAsync(userId);
                    if (u?.LastSeenAtUtc != null)
                    {
                        lastSeenIso = u.LastSeenAtUtc.Value.ToString("o");
                        _lastSeenUtc.TryAdd(userId, u.LastSeenAtUtc.Value);
                    }
                }
            }

            return new { isOnline, lastSeenUtc = lastSeenIso };
        }

        public async Task CallUser(string targetUserId, string callerName, string offerStr, bool isVideo, string callId)
        {
            var callerId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(callerId)) return;
            if (!await HasConversationAsync(callerId, targetUserId)) return;

            var caller = await _userManager.FindByIdAsync(callerId);
            var safeName = caller?.DisplayName ?? "Someone";

            await Clients.User(targetUserId).SendAsync("IncomingCall", callerId, safeName, offerStr, isVideo, callId);
        }

        public async Task AnswerCall(string targetUserId, string answerStr, string callId)
        {
            var callerId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(callerId)) return;
            if (!await HasConversationAsync(callerId, targetUserId)) return;

            await Clients.User(targetUserId).SendAsync("CallAnswered", Context.UserIdentifier, answerStr, callId);
        }

        public async Task DeclineCall(string targetUserId, string callId)
        {
            var callerId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(callerId)) return;
            if (!await HasConversationAsync(callerId, targetUserId)) return;

            await Clients.User(targetUserId).SendAsync("CallDeclined", Context.UserIdentifier, callId);
        }
        
        public async Task EndCall(string targetUserId, string callId)
        {
            var callerId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(callerId)) return;
            if (!await HasConversationAsync(callerId, targetUserId)) return;

            await Clients.User(targetUserId).SendAsync("CallEnded", Context.UserIdentifier, callId);
        }

        public async Task SendIceCandidate(string targetUserId, string candidateStr, string callId)
        {
            var callerId = Context.UserIdentifier;
            if (string.IsNullOrWhiteSpace(callerId)) return;
            if (!await HasConversationAsync(callerId, targetUserId)) return;

            await Clients.User(targetUserId).SendAsync("ReceiveIceCandidate", Context.UserIdentifier, candidateStr, callId);
        }
    }
}
