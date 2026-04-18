using Kindo.Models;
using Kindo.Services;
using Kindo.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Kindo.Controllers
{
    public class ProfileController : Controller
    {
        private static readonly HashSet<string> AllowedSettingsSections = new(StringComparer.OrdinalIgnoreCase)
        {
            "privacy",
            "security",
            "faq",
            "contact"
        };

        private readonly IUserService _userService;
        private readonly IKindoService _kindoService;
        private readonly IFileService _fileService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(IUserService userService, IKindoService kindoService, IFileService fileService, UserManager<ApplicationUser> userManager)
        {
            _userService = userService;
            _kindoService = kindoService;
            _fileService = fileService;
            _userManager = userManager;
        }

        [Route("Profile/{userId}")]
        [AllowAnonymous]
        public async Task<IActionResult> Index(string userId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            try
            {
                var vm = await _userService.GetProfileAsync(userId, currentUser?.Id);
                return View(vm);
            }
            catch
            {
                return NotFound();
            }
        }

        [Authorize]
        [HttpGet("Profile/Edit")]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var vm = new EditProfileViewModel
            {
                DisplayName = user.DisplayName ?? "",
                Bio = user.Bio,
                City = user.City,
                Country = user.Country,
                IsAnonymousByDefault = user.IsAnonymousByDefault,
                ShowFollowersToOthers = user.ShowFollowersToOthers,
                ShowFollowingToOthers = user.ShowFollowingToOthers,
                CurrentAvatarUrl = user.AvatarUrl
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost("Profile/Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Challenge();
                if (model.ProfileImage != null && model.ProfileImage.Length > 0)
                {
                    if (!string.IsNullOrEmpty(user.AvatarUrl) && user.AvatarUrl.StartsWith("/uploads/"))
                    {
                        _fileService.DeleteFile(user.AvatarUrl);
                    }

                    try
                    {
                        var avatarUrl = await _fileService.SaveFileAsync(model.ProfileImage, "profiles");
                        user.AvatarUrl = avatarUrl;
                        await _userManager.UpdateAsync(user);
                    }
                    catch (ArgumentException ex)
                    {
                        ModelState.AddModelError(nameof(model.ProfileImage), ex.Message);
                        return View(model);
                    }
                }

                await _userService.UpdateProfileAsync(user.Id, model);
                return RedirectToAction(nameof(Index), new { userId = user.Id });
            }
            return View(model);
        }

        [Authorize]
        [HttpPost("Profile/ToggleFollow")]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("app-write")]
        public async Task<IActionResult> ToggleFollow(string userId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            await _userService.ToggleFollowAsync(currentUser.Id, userId);
            return RedirectToAction(nameof(Index), new { userId });
        }

        [Authorize]
        [HttpPost("Profile/RemoveAvatar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveAvatar()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!string.IsNullOrEmpty(user.AvatarUrl) && user.AvatarUrl.StartsWith("/uploads/"))
            {
                _fileService.DeleteFile(user.AvatarUrl);
            }
            user.AvatarUrl = null;
            await _userManager.UpdateAsync(user);
            TempData["Success"] = "Profile image removed.";
            return RedirectToAction(nameof(Edit));
        }

        [Authorize]
        [HttpGet("Profile/Saved")]
        public async Task<IActionResult> Saved()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var savedKindos = await _kindoService.GetSavedKindosAsync(user.Id);
            return View(savedKindos);
        }

        [Route("Profile/{userId}/Followers")]
        [AllowAnonymous]
        public async Task<IActionResult> Followers(string userId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var targetUser = await _userManager.FindByIdAsync(userId);
            if (targetUser == null) return NotFound();

            bool isMe = currentUser != null && currentUser.Id == userId;
            if (!isMe && !targetUser.ShowFollowersToOthers)
            {
                TempData["Error"] = "This user has kept their followers list private.";
                return RedirectToAction(nameof(Index), new { userId });
            }

            ViewBag.TargetUserDisplayName = targetUser.DisplayName ?? targetUser.UserName;
            ViewBag.TargetUserId = userId;
            var list = await _userService.GetFollowersAsync(userId, currentUser?.Id);
            return View(list);
        }

        [Route("Profile/{userId}/Following")]
        [AllowAnonymous]
        public async Task<IActionResult> Following(string userId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var targetUser = await _userManager.FindByIdAsync(userId);
            if (targetUser == null) return NotFound();

            bool isMe = currentUser != null && currentUser.Id == userId;
            if (!isMe && !targetUser.ShowFollowingToOthers)
            {
                TempData["Error"] = "This user has kept their following list private.";
                return RedirectToAction(nameof(Index), new { userId });
            }

            ViewBag.TargetUserDisplayName = targetUser.DisplayName ?? targetUser.UserName;
            ViewBag.TargetUserId = userId;
            var list = await _userService.GetFollowingAsync(userId, currentUser?.Id);
            return View(list);
        }

        [Authorize]
        [HttpGet("Settings/{section?}")]
        public async Task<IActionResult> Settings(string? section)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            section = string.IsNullOrWhiteSpace(section) ? "privacy" : section.Trim();
            if (!AllowedSettingsSections.Contains(section))
            {
                return RedirectToAction(nameof(Settings), new { section = "privacy" });
            }
            ViewBag.Section = section.ToLowerInvariant();

            var vm = new SettingsViewModel
            {
                IsAnonymousByDefault = user.IsAnonymousByDefault,
                ShowFollowersToOthers = user.ShowFollowersToOthers,
                ShowFollowingToOthers = user.ShowFollowingToOthers
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost("Settings/{section?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(string? section, SettingsViewModel model)
        {
            section = string.IsNullOrWhiteSpace(section) ? "privacy" : section.Trim();
            if (!AllowedSettingsSections.Contains(section))
            {
                section = "privacy";
            }

            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Challenge();

                await _userService.UpdateSettingsAsync(user.Id, model);
                TempData["Success"] = "Settings updated successfully!";
                return RedirectToAction(nameof(Settings), new { section = section.ToLowerInvariant() });
            }
            return View(model);
        }

        [Authorize]
        [HttpPost("Profile/DeleteAccount")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAccount()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                return RedirectToAction("Index", "Home");
            }
            
            TempData["Error"] = "Failed to delete account.";
            return RedirectToAction(nameof(Settings));
        }
    }
}
