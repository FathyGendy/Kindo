using Kindo.Models;

namespace Kindo.ViewModels
{
    public class KindoViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> MediaUrls { get; set; } = new();
        public bool IsAnonymous { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public DateTime PostedAt { get; set; }

        public string? AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public string? AuthorAvatarUrl { get; set; }

        public int? ParentKindoId { get; set; }
        public string? ParentKindoTitle { get; set; }

        public int PlantedSeedCount { get; set; }
        public int MovedMeCount { get; set; }
        public int WillDoThisCount { get; set; }
        public int CommentCount { get; set; }
        public int RippleDepth { get; set; }
        public int ChildCount { get; set; }

        public bool UserHasReactedPlantedSeed { get; set; }
        public bool UserHasReactedMovedMe { get; set; }
        public bool UserHasReactedWillDoThis { get; set; }
        public bool IsSavedByCurrentUser { get; set; }
        public string? CurrentUserId { get; set; }
        public string? Visibility { get; set; }

        public List<string> Tags { get; set; } = new List<string>();
        public List<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();
    }

    public class CommentViewModel
    {
        public int Id { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorAvatarUrl { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
