using System.ComponentModel.DataAnnotations;

public class SetPasswordFirstTimeRequest
{
    [Required, Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required, StringLength(256, MinimumLength = 8)]
    public string NewPassword { get; set; } = "";
}
