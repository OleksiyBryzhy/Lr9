using System.Collections.Generic;

namespace BLL.DTOs.EmergencyEvent;

public class CreateEmergencyEventDTO
{
    public string Title { get; set; }
    public string Type { get; set; }
    public string Description { get; set; }
    public DateTime StartTime { get; set; }
    public IEnumerable<int> LocationIds { get; set; } = new List<int>();
}
