using System.ComponentModel.DataAnnotations;

public class GetUsersByAdminRequest
{
    [Required, Range(1, int.MaxValue)]
    public int AdminId { get; set; }
}
