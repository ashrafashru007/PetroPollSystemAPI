public class LoginCredentialRow
{
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";
    public bool IsPasswordChanged { get; set; }
}
