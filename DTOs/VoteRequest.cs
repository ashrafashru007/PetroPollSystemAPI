using System.ComponentModel.DataAnnotations;

public class VoteRequest
{
    [Required, Range(1, int.MaxValue)]
    public int PollId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int OptionId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int UserId { get; set; }
}
