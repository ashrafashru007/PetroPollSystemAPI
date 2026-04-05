using System.ComponentModel.DataAnnotations;

public class DeleteUserRequest
{
    [Required, Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int AdminId { get; set; }
}
