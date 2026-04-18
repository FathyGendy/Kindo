using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Kindo.ViewModels
{
    public class CreateKindoViewModel
    {
        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200, ErrorMessage = "Title must be under 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(3000, ErrorMessage = "Description must be under 3000 characters")]
        public string Description { get; set; } = string.Empty;

        public List<IFormFile>? MediaFiles { get; set; }

        public bool IsAnonymous { get; set; }

        public string Visibility { get; set; } = "Public";

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        public string? Tags { get; set; } // Comma separated tags

        public int? ParentKindoId { get; set; } // If linking to a parent kindo
    }
}
