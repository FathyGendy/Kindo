using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Kindo.Models.Enums;

namespace Kindo.Models
{
    public class Report
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ReporterUserId { get; set; } = null!;
        [ForeignKey("ReporterUserId")]
        public ApplicationUser Reporter { get; set; } = null!;

        public ReportTargetType TargetType { get; set; }

        public int? KindoActId { get; set; }
        [ForeignKey("KindoActId")]
        public KindoAct? KindoAct { get; set; }

        public int? CommentId { get; set; }
        [ForeignKey("CommentId")]
        public Comment? Comment { get; set; }

        public ReportReason Reason { get; set; }

        [MaxLength(500)]
        public string? Details { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsResolved { get; set; } = false;
    }
}
