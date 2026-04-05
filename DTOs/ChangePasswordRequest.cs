using System.ComponentModel.DataAnnotations;

public class ChangePasswordRequest
{
    [Required, Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(128, MinimumLength = 1)]
    public string OldPassword { get; set; } = "";

    [Required, StringLength(128, MinimumLength = 6)]
    public string NewPassword { get; set; } = "";
}
