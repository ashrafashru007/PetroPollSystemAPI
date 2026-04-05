using System.ComponentModel.DataAnnotations;

public class RegisterRequest
{
    [Required, Range(1, int.MaxValue)]
    public int AdminId { get; set; }

    [Required, StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";
}
