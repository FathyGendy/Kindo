using Microsoft.AspNetCore.Mvc;

namespace Kindo.Controllers
{
    public class RippleChainController : Controller
    {
        [Route("RippleChain/{kindoId:int}")]
        public IActionResult Index(int kindoId)
        {
            ViewBag.KindoId = kindoId;
            return View(); // Just serves the view container for D3.js which fetches data via API
        }
    }

    public class ImpactMapController : Controller
    {
        [Route("ImpactMap/{userId}")]
        public IActionResult Index(string userId)
        {
            ViewBag.UserId = userId;
            return View(); // Just serves the view container for Leaflet.js which fetches data via API
        }

        [Route("ImpactMap/Global")]
        public IActionResult Global()
        {
            ViewBag.IsGlobal = true;
            return View("Index");
        }
    }
}
