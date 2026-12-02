namespace BrewHaven.Domain.Models;

public sealed class NewConcern
{
    public int? CustomerId { get; set; }          // null = walk-in guest
    public string? GuestName { get; set; }
    public string? GuestContact { get; set; }     // 11 digits or null
    public string Type { get; set; } = "";        // Feedback / Inquiry / Complaint
    public string Category { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public int? Rating { get; set; }              // 1-5, Feedback only
}
