using InformationSystem.Models;

namespace InformationSystem;

internal static class Session
{
    public static AppUser? CurrentUser { get; set; }

    public static bool IsAdmin => string.Equals(CurrentUser?.Role, "Admin", StringComparison.OrdinalIgnoreCase);

    public static void Clear() => CurrentUser = null;
}
