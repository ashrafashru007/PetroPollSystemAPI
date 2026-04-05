using System.ComponentModel.DataAnnotations;

public class ForgotPasswordRequest
{
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(128, MinimumLength = 6)]
    public string NewPassword { get; set; } = "";
}
