namespace BrewHaven.Domain.Entities;

/// <summary>A customer concern: Feedback, Inquiry or Complaint (logged by Staff, managed by Admin). Table: Feedback.</summary>
public sealed class Feedback
{
    public int FeedbackId { get; set; }
    public int? CustomerId { get; set; }
    public int BranchId { get; set; }
    public int SubmittedByUserId { get; set; }
    public string Type { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Message { get; set; } = "";
    public int? Rating { get; set; }
    public DateTime DateSubmitted { get; set; }
    public string Status { get; set; } = "";
    public string? ResolutionNotes { get; set; }
    public DateTime? DateResolved { get; set; }
    public string Category { get; set; } = "";
    public string SubmittedVia { get; set; } = "";
    public string? GuestName { get; set; }
    public string? GuestContact { get; set; }
    public string? InternalNotes { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsArchived { get; set; }
}
