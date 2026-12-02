namespace BrewHaven.Domain.Models;

public sealed class ConcernDetails
{
    public int FeedbackId { get; set; }
    public string Type { get; set; } = "";
    public string Category { get; set; } = "";
    public string Status { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public int? Rating { get; set; }
    public DateTime DateSubmitted { get; set; }
    public string SubmittedVia { get; set; } = "";
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = "";   // customer name, guest name, or "Walk-in guest"
    public string? CustomerContact { get; set; }
    public string? CustomerEmail { get; set; }
    public bool IsWalkInGuest { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = "";
    public string LoggedBy { get; set; } = "";
    public string? ResolutionNotes { get; set; }
    public string? InternalNotes { get; set; }
    public DateTime? DateResolved { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsArchived { get; set; }
}
