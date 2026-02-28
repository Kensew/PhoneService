namespace PhoneService.Classes;

public class User
{
    public int Id { get; set; }

    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public string? FullName { get; set; }

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public bool IsActive { get; set; } = true;
}