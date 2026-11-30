namespace Domain.Constants;

public static class UserRoles
{
    public const string Admin = "Admin";

    public const string User = "User";

    public static IReadOnlyList<string> All { get; } = [Admin, User];

    public static bool IsValid(string role)
    {
        return All.Contains(role, StringComparer.Ordinal);
    }
}
