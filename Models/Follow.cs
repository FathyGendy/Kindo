using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindo.Models
{
    public class Follow
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FollowerUserId { get; set; } = null!;
        [ForeignKey("FollowerUserId")]
        public ApplicationUser Follower { get; set; } = null!;

        [Required]
        public string FollowedUserId { get; set; } = null!;
        [ForeignKey("FollowedUserId")]
        public ApplicationUser Followed { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
