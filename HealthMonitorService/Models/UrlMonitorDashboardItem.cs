namespace HealthMonitorService.Models
{
    public class UrlMonitorDashboardItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public UrlMonitorResult LastResult { get; set; }
    }
}
