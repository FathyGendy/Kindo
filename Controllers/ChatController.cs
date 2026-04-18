using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Kindo.Models;
using Kindo.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace Kindo.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileService _fileService;

        public ChatController(IChatService chatService, UserManager<ApplicationUser> userManager, IFileService fileService)
        {
            _chatService = chatService;
            _userManager = userManager;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index(string? userId = null)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var conversations = await _chatService.GetUserConversationsAsync(currentUser.Id);
            ViewBag.ActiveUserId = userId;
            
            if (!string.IsNullOrEmpty(userId) && userId != currentUser.Id)
            {
                var activeConvo = await _chatService.EnsureConversationExistsAsync(currentUser.Id, userId);
                if (!conversations.Any(c => c.Id == activeConvo.Id))
                {
                    conversations.Insert(0, activeConvo);
                }
            }

            return View(conversations);
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(int conversationId, int skip = 0, int take = 50)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            var isParticipant = await _chatService.IsUserParticipantAsync(conversationId, currentUser.Id);
            if (!isParticipant) return Forbid();

            var messages = await _chatService.GetConversationMessagesAsync(conversationId, skip, take);

            return Json(messages.OrderBy(m => m.SentAt).Select(m => new {
                m.Id,
                m.Content,
                m.SenderId,
                SenderName = m.Sender?.DisplayName,
                SenderAvatar = m.Sender?.AvatarUrl,
                m.SentAt,
                m.EditedAtUtc,
                Type = m.Type.ToString(),
                m.AttachmentUrl,
                m.IsRead
            }));
        }

        [HttpPost]
        [EnableRateLimiting("chat-write")]
        public async Task<IActionResult> MarkRead([FromForm] int conversationId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            var isParticipant = await _chatService.IsUserParticipantAsync(conversationId, currentUser.Id);
            if (!isParticipant) return Forbid();

            var markedIds = await _chatService.MarkMessagesAsReadAsync(conversationId, currentUser.Id);
            return Ok(new { markedIds });
        }

        [HttpPost]
        [EnableRateLimiting("chat-write")]
        public async Task<IActionResult> EditMessage(int messageId, string newContent)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var editedMessage = await _chatService.EditMessageAsync(messageId, user.Id, newContent);
            if (editedMessage == null) return BadRequest("Could not edit message. Ensure it is text, sent by you, and within the 5-minute timeframe.");

            return Ok(new { success = true, id = editedMessage.Id, content = editedMessage.Content, editedAtUtc = editedMessage.EditedAtUtc });
        }

        [HttpDelete]
        [EnableRateLimiting("chat-write")]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var success = await _chatService.DeleteMessageAsync(messageId, user.Id);
            if (!success) return BadRequest("Could not delete message. Ensure it's sent by you and within the 5-minute timeframe.");

            return Ok(new { success = true });
        }

        [HttpPost]
        [EnableRateLimiting("chat-write")]
        public async Task<IActionResult> SendMessage([FromForm] int conversationId, [FromForm] string content, [FromForm] string? type = "Text", IFormFile? attachment = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isParticipant = await _chatService.IsUserParticipantAsync(conversationId, user.Id);
            if (!isParticipant) return Forbid();

            string? attachmentUrl = null;
            if (attachment != null && attachment.Length > 0)
            {
                try
                {
                    attachmentUrl = await _fileService.SaveFileAsync(attachment, "chat");
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            Enum.TryParse(type, true, out MessageType messageType);
            if (string.IsNullOrWhiteSpace(content)) {
                content = "Media Output";
            }

            Message message;
            try
            {
                message = await _chatService.SendMessageAsync(conversationId, user.Id, content, messageType, attachmentUrl);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            return Json(new {
                message.Id,
                message.Content,
                message.SenderId,
                SenderName = user.DisplayName,
                SenderAvatar = user.AvatarUrl,
                message.SentAt,
                message.EditedAtUtc,
                Type = message.Type.ToString(),
                message.AttachmentUrl,
                message.IsRead
            });
        }
    }
}
