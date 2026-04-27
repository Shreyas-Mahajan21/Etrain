using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TrainService.Models;

public class trRoute
{
    [Key]
    public int RouteId { get; set; }

    public int TrainId { get; set; }
    [JsonIgnore]
    public Train? Train { get; set; }

    public string? StationName { get; set; }

    public TimeSpan ArrivalTime { get; set; }
    public TimeSpan DepartureTime { get; set; }

    public int StopOrder { get; set; } // sequence
}