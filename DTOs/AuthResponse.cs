public class AuthResponse
{
    public int Status { get; set; }
    public string Message { get; set; } = "";
    public int? UserId { get; set; }
    public string? Name { get; set; }
    public bool? IsPasswordChanged { get; set; }
}
