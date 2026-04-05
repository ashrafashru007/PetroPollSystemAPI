using System.ComponentModel.DataAnnotations;

public class CreatePollRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int AdminId { get; set; }
}
