namespace AirportAPI.Models;

public class LuggageItem
{
    public int LuggageId { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string PassengerName { get; set; } = string.Empty;
    public string FlightNo { get; set; } = string.Empty;
    public string SourcePlace { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public decimal WeightKg { get; set; }
    public string Status { get; set; } = "Checked-In";
    public string Email { get; set; } = string.Empty;
    public DateTime AddedDate { get; set; } = DateTime.Today;
}

public static class LuggageRules
{
    public static readonly string[] Cities =
        ["Bangalore", "Delhi", "Mumbai", "Hyderabad", "Chennai", "Kolkata", "Goa"];

    public static readonly string[] Statuses =
        ["Checked-In", "In-Transit", "Arrived", "Lost", "Claimed", "Delivered"];
}
