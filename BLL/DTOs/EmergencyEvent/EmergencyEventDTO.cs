using System.Collections.Generic;

namespace BLL.DTOs.EmergencyEvent;

public class EmergencyEventDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Type { get; set; }
    public string Description { get; set; }
    public DateTime StartTime { get; set; }
    public string Status { get; set; }
    public IEnumerable<int> LocationIds { get; set; } = new List<int>();
}
