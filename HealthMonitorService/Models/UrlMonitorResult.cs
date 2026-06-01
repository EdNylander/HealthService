namespace HealthMonitorService.Models
{
    public class UrlMonitorResult
    {
        public int Id { get; set; }
        public int UrlMonitorTargetId { get; set; }
        public int? HttpStatusCode { get; set; }
        public int? ResponseTimeMs { get; set; }
        public bool IsHealthy { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CheckedDate { get; set; }

        public virtual UrlMonitorTarget UrlMonitorTarget { get; set; } = null!;
    }
}
