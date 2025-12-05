namespace Catalog.DAL.Entities
{
    public class EmergencyEvent
    {
        public int EmergencyEventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public string Status { get; set; } = string.Empty;

        public IEnumerable<Location> Locations { get; set; } = new List<Location>();
    }
}
