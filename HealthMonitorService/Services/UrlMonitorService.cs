using System.Diagnostics;
using HealthMonitorService.Data;
using HealthMonitorService.Models;

namespace HealthMonitorService.Services
{
    public class UrlMonitorService
    {
        private readonly ApplicationDbContext _db;

        public UrlMonitorService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task CheckUrls()
        {
            var targets = _db.UrlMonitorTargets
                .Where(x => x.IsActive)
                .ToList();

            foreach (var target in targets)
            {
                var result = await CheckUrl(target);
                _db.UrlMonitorResults.Add(result);
            }

            await _db.SaveChangesAsync();
        }

        private async Task<UrlMonitorResult> CheckUrl(UrlMonitorTarget target)
        {
            var stopwatch = new Stopwatch();

            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(10);

                stopwatch.Start();
                var response = await client.GetAsync(target.Url);
                stopwatch.Stop();

                return new UrlMonitorResult
                {
                    UrlMonitorTargetId = target.Id,
                    HttpStatusCode = (int)response.StatusCode,
                    ResponseTimeMs = (int)stopwatch.ElapsedMilliseconds,
                    IsHealthy = response.IsSuccessStatusCode,
                    CheckedDate = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                return new UrlMonitorResult
                {
                    UrlMonitorTargetId = target.Id,
                    HttpStatusCode = null,
                    ResponseTimeMs = stopwatch.ElapsedMilliseconds > 0
                        ? (int)stopwatch.ElapsedMilliseconds
                        : null,
                    IsHealthy = false,
                    ErrorMessage = ex.Message,
                    CheckedDate = DateTime.Now
                };
            }
        }
    }
}