using System.Text.Json.Serialization;

namespace TrainService.Models;

public class Train
{
    public int TrainId { get; set; }
    public string? TrainName { get; set; }

    public string? Source { get; set; }
    public string? Destination { get; set; }
    public string RunningDays { get; set; } = "Daily";

    public TimeSpan DepartureTime { get; set; }
    public TimeSpan ArrivalTime { get; set; }

    public decimal BaseFarePerKm { get; set; }
    [JsonIgnore]
    public List<trRoute>? Routes { get; set; }
    public List<Coach> ?Coaches { get; set; }
}