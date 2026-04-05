using System.ComponentModel.DataAnnotations;

public class SetResultVisibilityRequest
{
    [Required, Range(1, int.MaxValue)]
    public int PollId { get; set; }

    [Required]
    public bool IsVisible { get; set; }
}
