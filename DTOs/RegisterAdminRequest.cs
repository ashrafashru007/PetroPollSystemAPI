using System.ComponentModel.DataAnnotations;

public class RegisterAdminRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(128, MinimumLength = 6)]
    public string Password { get; set; } = "";
}
