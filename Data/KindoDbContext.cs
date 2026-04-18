using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Kindo.Models;
using Kindo.Models.Enums;

namespace Kindo.Data
{
    public class KindoDbContext : IdentityDbContext<ApplicationUser>
    {
        public KindoDbContext(DbContextOptions<KindoDbContext> options)
            : base(options)
        {
        }

        public DbSet<KindoAct> Kindos { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<KindoTag> KindoTags { get; set; }
        public DbSet<Reaction> Reactions { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Challenge> Challenges { get; set; }
        public DbSet<ChallengeParticipant> ChallengeParticipants { get; set; }
        public DbSet<ChallengeCompletion> ChallengeCompletions { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<UserBadge> UserBadges { get; set; }
        public DbSet<Follow> Follows { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<SavedKindo> SavedKindos { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ConversationParticipant> ConversationParticipants { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<KindoAct>(entity =>
            {
                entity.HasIndex(k => k.ParentKindoId);
                entity.HasIndex(k => k.UserId);
                entity.HasIndex(k => k.PostedAt);
                entity.HasIndex(k => k.City);
                entity.HasIndex(k => k.Country);
                entity.HasIndex(k => new { k.UserId, k.PostedAt });
                entity.HasOne(k => k.ParentKindo)
                      .WithMany(k => k.ChildKindos)
                      .HasForeignKey(k => k.ParentKindoId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(k => k.User)
                      .WithMany(u => u.Kindos)
                      .HasForeignKey(k => k.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            builder.Entity<KindoTag>(entity =>
            {
                entity.HasKey(kt => new { kt.KindoActId, kt.TagId });

                entity.HasOne(kt => kt.KindoAct)
                      .WithMany(k => k.KindoTags)
                      .HasForeignKey(kt => kt.KindoActId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(kt => kt.Tag)
                      .WithMany(t => t.KindoTags)
                      .HasForeignKey(kt => kt.TagId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            builder.Entity<Reaction>(entity =>
            {
                entity.HasIndex(r => new { r.UserId, r.KindoActId, r.Type }).IsUnique();

                entity.HasOne(r => r.KindoAct)
                      .WithMany(k => k.Reactions)
                      .HasForeignKey(r => r.KindoActId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.User)
                      .WithMany(u => u.Reactions)
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<Comment>(entity =>
            {
                entity.HasIndex(c => c.KindoActId);

                entity.HasOne(c => c.KindoAct)
                      .WithMany(k => k.Comments)
                      .HasForeignKey(c => c.KindoActId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.User)
                      .WithMany(u => u.Comments)
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<Report>(entity =>
            {
                entity.HasOne(r => r.KindoAct)
                      .WithMany(k => k.Reports)
                      .HasForeignKey(r => r.KindoActId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(r => r.Comment)
                      .WithMany(c => c.Reports)
                      .HasForeignKey(r => r.CommentId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<Challenge>(entity =>
            {
                entity.HasIndex(c => c.ExpiresAt);
                entity.HasIndex(c => c.CreatorUserId);

                entity.HasOne(c => c.Creator)
                      .WithMany(u => u.CreatedChallenges)
                      .HasForeignKey(c => c.CreatorUserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            builder.Entity<ChallengeParticipant>(entity =>
            {
                entity.HasIndex(cp => new { cp.UserId, cp.ChallengeId }).IsUnique();

                entity.HasOne(cp => cp.Challenge)
                      .WithMany(c => c.Participants)
                      .HasForeignKey(cp => cp.ChallengeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cp => cp.User)
                      .WithMany(u => u.ChallengeParticipations)
                      .HasForeignKey(cp => cp.UserId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<ChallengeCompletion>(entity =>
            {
                entity.HasIndex(cc => new { cc.UserId, cc.ChallengeId }).IsUnique();

                entity.HasOne(cc => cc.Challenge)
                      .WithMany(c => c.Completions)
                      .HasForeignKey(cc => cc.ChallengeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cc => cc.User)
                      .WithMany(u => u.ChallengeCompletions)
                      .HasForeignKey(cc => cc.UserId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(cc => cc.KindoAct)
                      .WithMany()
                      .HasForeignKey(cc => cc.KindoActId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<Follow>(entity =>
            {
                entity.HasIndex(f => new { f.FollowerUserId, f.FollowedUserId }).IsUnique();

                entity.HasOne(f => f.Follower)
                      .WithMany(u => u.Following)
                      .HasForeignKey(f => f.FollowerUserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Followed)
                      .WithMany(u => u.Followers)
                      .HasForeignKey(f => f.FollowedUserId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<UserBadge>(entity =>
            {
                entity.HasIndex(ub => new { ub.UserId, ub.BadgeId }).IsUnique();

                entity.HasOne(ub => ub.Badge)
                      .WithMany(b => b.UserBadges)
                      .HasForeignKey(ub => ub.BadgeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ub => ub.User)
                      .WithMany(u => u.UserBadges)
                      .HasForeignKey(ub => ub.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            builder.Entity<Badge>(entity =>
            {
                entity.HasIndex(b => b.Key).IsUnique();
            });
            builder.Entity<Notification>(entity =>
            {
                entity.HasIndex(n => new { n.UserId, n.IsRead });

                entity.HasOne(n => n.User)
                      .WithMany(u => u.Notifications)
                      .HasForeignKey(n => n.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
            builder.Entity<SavedKindo>(entity =>
            {
                entity.HasKey(sk => sk.Id);
                entity.HasIndex(sk => new { sk.UserId, sk.KindoActId }).IsUnique();

                entity.HasOne(sk => sk.User)
                      .WithMany(u => u.SavedKindos)
                      .HasForeignKey(sk => sk.UserId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(sk => sk.KindoAct)
                      .WithMany(k => k.SavedBy)
                      .HasForeignKey(sk => sk.KindoActId)
                      .OnDelete(DeleteBehavior.NoAction); // Fix cascade cycle
            });
            builder.Entity<Conversation>(entity =>
            {
                entity.HasOne(c => c.Initiator)
                      .WithMany()
                      .HasForeignKey(c => c.InitiatorId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<ConversationParticipant>(entity =>
            {
                entity.HasKey(cp => new { cp.ConversationId, cp.UserId });

                entity.HasOne(cp => cp.Conversation)
                      .WithMany(c => c.Participants)
                      .HasForeignKey(cp => cp.ConversationId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(cp => cp.User)
                      .WithMany()
                      .HasForeignKey(cp => cp.UserId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            builder.Entity<Message>(entity =>
            {
                entity.HasOne(m => m.Conversation)
                      .WithMany(c => c.Messages)
                      .HasForeignKey(m => m.ConversationId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(m => m.Sender)
                      .WithMany()
                      .HasForeignKey(m => m.SenderId)
                      .OnDelete(DeleteBehavior.NoAction);
            });
            SeedData(builder);
        }

        private static void SeedData(ModelBuilder builder)
        {
            builder.Entity<Tag>().HasData(
                new Tag { Id = 1, Name = "Random Kindness", Description = "Unexpected acts of kindness to strangers" },
                new Tag { Id = 2, Name = "Community", Description = "Acts that strengthen local communities" },
                new Tag { Id = 3, Name = "Environment", Description = "Eco-friendly and environmental kindness" },
                new Tag { Id = 4, Name = "Mentorship", Description = "Teaching, guiding, or mentoring someone" },
                new Tag { Id = 5, Name = "Generosity", Description = "Giving time, money, or resources" },
                new Tag { Id = 6, Name = "Emotional Support", Description = "Listening, comforting, being there for someone" },
                new Tag { Id = 7, Name = "Healthcare", Description = "Acts related to health and wellness" },
                new Tag { Id = 8, Name = "Education", Description = "Helping someone learn or access education" },
                new Tag { Id = 9, Name = "Animal Welfare", Description = "Kindness toward animals" },
                new Tag { Id = 10, Name = "Accessibility", Description = "Making the world more accessible" }
            );
            builder.Entity<Badge>().HasData(
                new Badge { Id = 1, Key = "chain_starter", Name = "Chain Starter", Description = "Your kindo inspired someone else to act", IconName = "link" },
                new Badge { Id = 2, Key = "global_ripple", Name = "Global Ripple", Description = "Your ripple chain spans 3 or more countries", IconName = "globe", Threshold = 3 },
                new Badge { Id = 3, Key = "streak_7", Name = "Week of Kindness", Description = "Posted a kindo every day for 7 days straight", IconName = "flame", Threshold = 7 },
                new Badge { Id = 4, Key = "streak_30", Name = "30-Day Streak", Description = "Posted a kindo every day for 30 days straight", IconName = "zap", Threshold = 30 },
                new Badge { Id = 5, Key = "kindness_catalyst", Name = "Kindness Catalyst", Description = "One of your kindos inspired 10+ others", IconName = "sparkles", Threshold = 10 },
                new Badge { Id = 6, Key = "community_builder", Name = "Community Builder", Description = "You have 50+ followers", IconName = "users", Threshold = 50 },
                new Badge { Id = 7, Key = "first_kindo", Name = "First Step", Description = "Posted your very first kindo", IconName = "footprints" },
                new Badge { Id = 8, Key = "challenger", Name = "Challenger", Description = "Created your first kindness challenge", IconName = "trophy" },
                new Badge { Id = 9, Key = "challenge_completer", Name = "Challenge Accepted", Description = "Completed your first challenge", IconName = "check-circle" },
                new Badge { Id = 10, Key = "ripple_5", Name = "Ripple Effect", Description = "Your ripple chain has reached depth 5", IconName = "waves", Threshold = 5 }
            );
        }
    }
}
