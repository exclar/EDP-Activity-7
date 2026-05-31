namespace InformationSystem.Models;

public sealed class AppUser
{
    public int UserId { get; init; }
    public string Username { get; init; } = "";
    public string Email { get; init; } = "";
    public string FullName { get; init; } = "";
    public string Role { get; init; } = "User";
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
}
