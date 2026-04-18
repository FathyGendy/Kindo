using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindo.Models
{
    public class Tag
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        [MaxLength(200)]
        public string? Description { get; set; }

        public ICollection<KindoTag> KindoTags { get; set; } = new List<KindoTag>();
    }

    /// <summary>
    /// Join table for many-to-many between KindoAct and Tag.
    /// </summary>
    public class KindoTag
    {
        public int KindoActId { get; set; }
        [ForeignKey("KindoActId")]
        public KindoAct KindoAct { get; set; } = null!;

        public int TagId { get; set; }
        [ForeignKey("TagId")]
        public Tag Tag { get; set; } = null!;
    }
}
