using System.Text.Json.Serialization;

namespace TrainService.Models;
public class Coach
{
    public int CoachId { get; set; }

    public int TrainId { get; set; }
    [JsonIgnore]
    public Train? Train { get; set; }

    public string? CoachType { get; set; }  // "AC", "SL", "3A", "2A", "GEN"
    public int SeatCount { get; set; }
    public decimal PriceMultiplier { get; set; } // AC=2.0, SL=1.0, GEN=0.5
}