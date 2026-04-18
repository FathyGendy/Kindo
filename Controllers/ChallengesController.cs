using Kindo.Models;
using Kindo.Repositories;
using Kindo.Services;
using Kindo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Kindo.Controllers
{
    [Authorize]
    public class ChallengesController : Controller
    {
        private readonly IChallengeService _challengeService;
        private readonly IKindoRepository _kindoRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChallengesController(IChallengeService challengeService, IKindoRepository kindoRepository, UserManager<ApplicationUser> userManager)
        {
            _challengeService = challengeService;
            _kindoRepository = kindoRepository;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(int page = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            var vm = await _challengeService.GetActiveChallengesAsync(page, 10, user?.Id);
            return View(vm); // Returns List<ChallengeViewModel>
        }

        [AllowAnonymous]
        public async Task<IActionResult> Detail(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var vm = await _challengeService.GetChallengeDetailsAsync(id, user?.Id);
            
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateChallengeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateChallengeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return Challenge();

                var challenge = await _challengeService.CreateAsync(model, user.Id);
                return RedirectToAction(nameof(Detail), new { id = challenge.Id });
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            await _challengeService.AcceptChallengeAsync(id, user.Id);
            return RedirectToAction(nameof(Detail), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int challengeId, int proofKindoId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (proofKindoId <= 0)
            {
                TempData["Error"] = "Please enter a valid Kindo ID.";
                return RedirectToAction(nameof(Detail), new { id = challengeId });
            }

            var proof = await _kindoRepository.GetByIdAsync(proofKindoId);
            if (proof == null)
            {
                TempData["Error"] = "We couldn't find a Kindo with that ID. Create a Kindo first, then use its ID from the Kindo URL (e.g., /Kindos/Detail/123).";
                return RedirectToAction(nameof(Detail), new { id = challengeId });
            }

            if (!string.Equals(proof.UserId, user.Id, StringComparison.Ordinal))
            {
                TempData["Error"] = "That Kindo doesn't belong to your account.";
                return RedirectToAction(nameof(Detail), new { id = challengeId });
            }

            var success = await _challengeService.CompleteChallengeAsync(challengeId, user.Id, proofKindoId);
            TempData[success ? "Success" : "Error"] = success
                ? "Proof submitted successfully!"
                : "Couldn't submit proof. Make sure you've accepted the challenge and haven't already completed it.";

            return RedirectToAction(nameof(Detail), new { id = challengeId });
        }
    }
}
