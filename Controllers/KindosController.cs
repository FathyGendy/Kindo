using Kindo.Models;
using Kindo.Services;
using Kindo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Kindo.Controllers
{
    [Authorize]
    public class KindosController : Controller
    {
        private readonly IKindoService _kindoService;
        private readonly IFileService _fileService;
        private readonly UserManager<ApplicationUser> _userManager;

        public KindosController(IKindoService kindoService, IFileService fileService, UserManager<ApplicationUser> userManager)
        {
            _kindoService = kindoService;
            _fileService = fileService;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Feed(int page = 1, string? tagFilter = null, string? cityFilter = null, string? countryFilter = null, string? userNameFilter = null)
        {
            var user = await _userManager.GetUserAsync(User);
            int pageSize = 10;
            var vm = await _kindoService.GetFeedAsync(page, pageSize, tagFilter, cityFilter, countryFilter, userNameFilter, user?.Id);
            return View(vm);
        }

        public async Task<IActionResult> Following(int page = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            int pageSize = 10;
            var vm = await _kindoService.GetFollowingFeedAsync(user.Id, page, pageSize);
            return View("Feed", vm); // Reuses the Feed view
        }

        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            string? currentUserId = user?.Id;

            var vm = await _kindoService.GetKindoDetailsAsync(id, currentUserId);
            if (vm == null) return NotFound();

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? parentKindoId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var vm = new CreateKindoViewModel 
            { 
                ParentKindoId = parentKindoId,
                IsAnonymous = user?.IsAnonymousByDefault ?? false
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateKindoViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Challenge();

                var newKindo = await _kindoService.CreateAsync(model, user.Id);
                if (model.MediaFiles != null && model.MediaFiles.Any())
                {
                    foreach (var file in model.MediaFiles)
                    {
                        if (file.Length > 0)
                        {
                            try
                            {
                                var mediaUrl = await _fileService.SaveFileAsync(file, "kindos");
                                newKindo.MediaUrls.Add(mediaUrl);
                            }
                            catch (ArgumentException)
                            {
                            }
                        }
                    }
                    var dbContext = HttpContext.RequestServices.GetRequiredService<Kindo.Data.KindoDbContext>();
                    dbContext.Update(newKindo);
                    await dbContext.SaveChangesAsync();
                }
                
                return RedirectToAction(nameof(Detail), new { id = newKindo.Id });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            await _kindoService.DeleteAsync(id, user.Id);
            return RedirectToAction(nameof(Feed));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("app-write")]
        public async Task<IActionResult> ToggleSave(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var isSaved = await _kindoService.ToggleSaveKindoAsync(id, user.Id);
            return Json(new { saved = isSaved });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var dbContext = HttpContext.RequestServices.GetRequiredService<Kindo.Data.KindoDbContext>();
            var kindo = await dbContext.Kindos.FindAsync(id);
            if (kindo == null) return NotFound();
            if (kindo.UserId != user.Id) return Forbid();

            var vm = new EditKindoViewModel
            {
                Id = kindo.Id,
                Title = kindo.Title,
                Description = kindo.Description,
                Visibility = kindo.Visibility.ToString(),
                ExistingMediaUrls = kindo.MediaUrls?.ToList() ?? new List<string>()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditKindoViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var dbContext = HttpContext.RequestServices.GetRequiredService<Kindo.Data.KindoDbContext>();
            var kindo = await dbContext.Kindos.FindAsync(model.Id);
            if (kindo == null) return NotFound();
            if (kindo.UserId != user.Id) return Forbid();

            kindo.Title = model.Title;
            kindo.Description = model.Description;
            Enum.TryParse<Models.KindoVisibility>(model.Visibility, out var visibility);
            kindo.Visibility = visibility;
            if (!string.IsNullOrEmpty(model.RemovedMediaUrls))
            {
                var removedList = model.RemovedMediaUrls.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var removedUrl in removedList)
                {
                    if (kindo.MediaUrls.Contains(removedUrl))
                    {
                        kindo.MediaUrls.Remove(removedUrl);
                    }
                }
            }
            if (model.NewMediaFiles != null && model.NewMediaFiles.Any())
            {
                foreach (var file in model.NewMediaFiles)
                {
                    try
                    {
                        var fileUrl = await _fileService.SaveFileAsync(file, "kindos");
                        if (!string.IsNullOrEmpty(fileUrl))
                        {
                            kindo.MediaUrls.Add(fileUrl);
                        }
                    }
                    catch (ArgumentException)
                    {
                    }
                }
            }

            dbContext.Update(kindo);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Detail), new { id = kindo.Id });
        }
    }
}
