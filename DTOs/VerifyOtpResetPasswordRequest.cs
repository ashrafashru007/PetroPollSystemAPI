using System.ComponentModel.DataAnnotations;

public class VerifyOtpResetPasswordRequest
{
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(10, MinimumLength = 6)]
    public string OtpCode { get; set; } = "";

    [Required, StringLength(128, MinimumLength = 6)]
    public string NewPassword { get; set; } = "";
}
