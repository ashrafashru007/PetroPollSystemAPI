using System.ComponentModel.DataAnnotations;

public class AddOptionRequest
{
    [Required, Range(1, int.MaxValue)]
    public int PollId { get; set; }

    [Required, StringLength(300, MinimumLength = 1)]
    public string OptionText { get; set; } = "";
}
