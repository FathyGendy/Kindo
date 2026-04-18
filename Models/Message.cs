namespace Kindo.Models
{
    public enum MessageType
    {
        Text = 0,
        Image = 1,
        Video = 2,
        File = 3,
        VoiceNote = 4,
        CallLog = 5 // System message indicating a call happened
    }

    public class Message
    {
        public int Id { get; set; }

        public int ConversationId { get; set; }
        public Conversation? Conversation { get; set; }

        public string SenderId { get; set; } = string.Empty;
        public ApplicationUser? Sender { get; set; }

        public string Content { get; set; } = string.Empty;

        public string? AttachmentUrl { get; set; } 
        
        public MessageType Type { get; set; } = MessageType.Text;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public DateTime? EditedAtUtc { get; set; }
        public bool IsRead { get; set; } = false;
    }
}
