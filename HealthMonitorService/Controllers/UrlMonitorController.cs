using HealthMonitorService.Data;
using HealthMonitorService.Models;
using HealthMonitorService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthMonitorService.Controllers
{
    public class UrlMonitorController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UrlMonitorService _urlMonitorService;

        public UrlMonitorController(
            ApplicationDbContext db,
            UrlMonitorService urlMonitorService)
        {
            _db = db;
            _urlMonitorService = urlMonitorService;
        }

        public async Task<IActionResult> Index()
        {
            var targets = await _db.UrlMonitorTargets
                .Where(x => x.IsActive)
                .ToListAsync();

            var model = targets.Select(x => new UrlMonitorDashboardItem
            {
                Id = x.Id,
                Name = x.Name,
                Url = x.Url,
                LastResult = _db.UrlMonitorResults
                    .Where(r => r.UrlMonitorTargetId == x.Id)
                    .OrderByDescending(r => r.CheckedDate)
                    .FirstOrDefault()
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> History(int id)
        {
            var target = await _db.UrlMonitorTargets.FindAsync(id);

            ViewBag.Target = target;

            var results = await _db.UrlMonitorResults
                .Where(x => x.UrlMonitorTargetId == id)
                .OrderByDescending(x => x.CheckedDate)
                .Take(100)
                .ToListAsync();

            return View(results);
        }

        [HttpPost]
        public async Task<IActionResult> RunNow()
        {
            await _urlMonitorService.CheckUrls();

            return RedirectToAction("Index");
        }
    }
}