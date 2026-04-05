using System.ComponentModel.DataAnnotations;

public class DeleteAdminRequest
{
    [Required, Range(1, int.MaxValue)]
    public int AdminId { get; set; }
}
