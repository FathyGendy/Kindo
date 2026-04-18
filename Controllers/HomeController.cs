using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kindo.Data;
using System.Threading.Tasks;

namespace Kindo.Controllers
{
    public class HomeController : Controller
    {
        private readonly KindoDbContext _context;

        public HomeController(KindoDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalRipples = await _context.Kindos.CountAsync();
            return View();
        }

        public async Task<IActionResult> About()
        {
            int actualCount = await _context.Kindos.CountAsync();
            int goal = 10000;
            double percent = (double)actualCount / goal * 100;
            
            ViewBag.TotalRipples = actualCount;
            ViewBag.Goal = goal;
            ViewBag.ProgressPercent = percent > 100 ? 100 : percent;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Terms()
        {
            return View();
        }
    }
}