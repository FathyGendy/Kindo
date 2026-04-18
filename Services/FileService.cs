using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Kindo.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private const string UploadsRootFolderName = "uploads";
        private const string AppDataFolderName = "App_Data";

        private static readonly HashSet<string> ProfileExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };

        private static readonly HashSet<string> KindoExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp",
            ".mp4", ".webm", ".ogg"
        };

        private static readonly HashSet<string> ChatExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp",
            ".mp4", ".webm", ".ogg",
            ".pdf", ".txt", ".docx", ".xlsx", ".pptx"
        };

        private static readonly Dictionary<string, long> MaxBytesByFolder = new(StringComparer.OrdinalIgnoreCase)
        {
            ["profiles"] = 5L * 1024 * 1024,
            ["chat"] = 25L * 1024 * 1024,
            ["kindos"] = 50L * 1024 * 1024
        };

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null.");

            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentException("Folder name is required.");

            folderName = folderName.Trim();
            if (!MaxBytesByFolder.TryGetValue(folderName, out var maxBytes))
                throw new ArgumentException("Unsupported upload folder.");

            if (file.Length > maxBytes)
                throw new ArgumentException($"File is too large. Max allowed is {maxBytes} bytes.");

            var originalName = Path.GetFileName(file.FileName ?? string.Empty);
            var ext = Path.GetExtension(originalName);
            if (string.IsNullOrWhiteSpace(ext))
                throw new ArgumentException("File extension is required.");

            HashSet<string> allowed = folderName.Equals("profiles", StringComparison.OrdinalIgnoreCase)
                ? ProfileExtensions
                : folderName.Equals("kindos", StringComparison.OrdinalIgnoreCase)
                    ? KindoExtensions
                    : ChatExtensions;

            if (!allowed.Contains(ext))
                throw new ArgumentException("File type is not allowed.");
            var uploadsFolder = Path.Combine(_env.ContentRootPath, AppDataFolderName, UploadsRootFolderName, folderName);
            
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString("N") + ext.ToLowerInvariant();
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return $"/uploads/{folderName}/{uniqueFileName}";
        }

        public void DeleteFile(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return;
            if (!fileUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
                return;
            var relativeUnderUploads = fileUrl.Substring("/uploads/".Length).TrimStart('/');

            var uploadsRoot = Path.GetFullPath(Path.Combine(_env.ContentRootPath, AppDataFolderName, UploadsRootFolderName));
            var absolutePath = Path.GetFullPath(Path.Combine(uploadsRoot, relativeUnderUploads));

            if (!absolutePath.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                && !absolutePath.Equals(uploadsRoot, StringComparison.OrdinalIgnoreCase))
                return;

            if (File.Exists(absolutePath))
            {
                File.Delete(absolutePath);
            }
        }
    }
}
