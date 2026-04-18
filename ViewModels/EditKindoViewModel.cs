using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Kindo.ViewModels
{
    public class EditKindoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200, ErrorMessage = "Title must be under 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(3000, ErrorMessage = "Description must be under 3000 characters")]
        public string Description { get; set; } = string.Empty;

        public string Visibility { get; set; } = "Public";

        public List<string> ExistingMediaUrls { get; set; } = new();

        public string? RemovedMediaUrls { get; set; }

        public List<IFormFile>? NewMediaFiles { get; set; }
    }
}
