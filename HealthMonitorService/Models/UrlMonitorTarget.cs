namespace HealthMonitorService.Models
{
    public class UrlMonitorTarget
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int IntervalMinutes { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual ICollection<UrlMonitorResult> Results { get; set; } = new List<UrlMonitorResult>();
    }
}
