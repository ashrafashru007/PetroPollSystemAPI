using System.ComponentModel.DataAnnotations;

public class GenerateOtpRequest
{
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";
}
