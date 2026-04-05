using System.ComponentModel.DataAnnotations;

public class LoginRequest
{
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(128, MinimumLength = 1)]
    public string Password { get; set; } = "";

    [Required, StringLength(20, MinimumLength = 1)]
    public string Role { get; set; } = "";
}
