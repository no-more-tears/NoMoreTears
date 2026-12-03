namespace NoMoreTears.Modules.Trust.HostSide.Endpoints;

internal static class UserRoles
{
    /// <summary>
    ///     Whether the user acts as PlatformAdministrator, who reviews escalated measures.
    /// </summary>
    public static bool IsAdministrator(this ICurrentUserSession session) =>
        session.Roles?.Contains(UserRole.PlatformAdministrator) == true;
}