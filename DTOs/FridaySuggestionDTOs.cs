using System.ComponentModel.DataAnnotations;

// Admin creates a topic
public class CreateFridaySuggestionRequest
{
    [Required, Range(1, int.MaxValue)]
    public int AdminId { get; set; }

    [Required, StringLength(500, MinimumLength = 3)]
    public string Topic { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }
}

// User submits a suggestion
public class SubmitFridaySuggestionRequest
{
    [Required, Range(1, int.MaxValue)]
    public int FridaySuggestionId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required, StringLength(500, MinimumLength = 1)]
    public string SuggestionText { get; set; } = "";
}

// Raw row from DB join (admin view)
public class FridaySuggestionRow
{
    public int Id { get; set; }
    public int AdminId { get; set; }
    public string Topic { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? EntryId { get; set; }
    public string? SuggestionText { get; set; }
    public DateTime? SubmittedAt { get; set; }
}

// Admin DTO — one topic with anonymous entries
public class FridaySuggestionDto
{
    public int Id { get; set; }
    public string Topic { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<FridaySuggestionEntryDto> Entries { get; set; } = new();
}

// Anonymous entry — no user info exposed
public class FridaySuggestionEntryDto
{
    public int Id { get; set; }
    public string SuggestionText { get; set; } = "";
    public DateTime SubmittedAt { get; set; }
}

// Active topic for user (no entries)
public class FridaySuggestionTopicDto
{
    public int Id { get; set; }
    public string Topic { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

// User's own submission
public class MyFridaySuggestionDto
{
    public bool HasSubmitted { get; set; }
    public string? SuggestionText { get; set; }
    public DateTime? SubmittedAt { get; set; }
}

// Generic status response
public class FridaySuggestionStatusRow
{
    public int Status { get; set; }
    public string Message { get; set; } = "";
    public int? Id { get; set; }
}

// My submission row from DB
public class MySubmissionRow
{
    public string SuggestionText { get; set; } = "";
    public DateTime SubmittedAt { get; set; }
}

// Request to toggle topic status
public class SetFridaySuggestionStatusRequest
{
    [Required, Range(1, int.MaxValue)]
    public int AdminId { get; set; }

    [Required]
    public bool IsActive { get; set; }
}
