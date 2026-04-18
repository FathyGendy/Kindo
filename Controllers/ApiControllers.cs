using Kindo.Models;
using Kindo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Kindo.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class RippleChainApiController : ControllerBase
    {
        private readonly IKindoService _kindoService;

        public RippleChainApiController(IKindoService kindoService)
        {
            _kindoService = kindoService;
        }

        [HttpGet("{kindoId}")]
        public async Task<IActionResult> GetTree(int kindoId)
        {
            var data = await _kindoService.GetRippleChainTreeDataAsync(kindoId);
            return Ok(data);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ImpactMapApiController : ControllerBase
    {
        private readonly IImpactMapService _impactMapService;

        public ImpactMapApiController(IImpactMapService impactMapService)
        {
            _impactMapService = impactMapService;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserMap(string userId)
        {
            var data = await _impactMapService.GetUserImpactMapDataAsync(userId);
            return Ok(data);
        }

        [HttpGet("Global")]
        public async Task<IActionResult> GetGlobalMap()
        {
            var data = await _impactMapService.GetGlobalImpactMapDataAsync();
            return Ok(data);
        }
    }

    [Authorize]
    [ApiController]
    [Route("api/kindos/{kindoId}/reactions")]
    public class ReactionsApiController : ControllerBase
    {
        private readonly IReactionService _reactionService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReactionsApiController(IReactionService reactionService, UserManager<ApplicationUser> userManager)
        {
            _reactionService = reactionService;
            _userManager = userManager;
        }

        [HttpPost("{reactionType}")]
        [EnableRateLimiting("app-write")]
        public async Task<IActionResult> Toggle(int kindoId, string reactionType)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var added = await _reactionService.ToggleReactionAsync(kindoId, userId, reactionType);
            var newCounts = await _reactionService.GetReactionCountsAsync(kindoId);

            return Ok(new { added, counts = newCounts });
        }
    }

    [Authorize]
    [ApiController]
    [Route("api/kindos/{kindoId}/comments")]
    public class CommentsApiController : ControllerBase
    {
        private readonly ICommentService _commentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentsApiController(ICommentService commentService, UserManager<ApplicationUser> userManager)
        {
            _commentService = commentService;
            _userManager = userManager;
        }

        [HttpPost]
        [EnableRateLimiting("comment-write")]
        public async Task<IActionResult> Add(int kindoId, [FromBody] string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return BadRequest("Text cannot be empty");

            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var comment = await _commentService.AddCommentAsync(kindoId, userId, text);
            return Ok(comment);
        }
    }
}
