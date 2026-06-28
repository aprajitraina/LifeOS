namespace BuildingBlocks.Application.CrossCutting;

/// <summary>
/// Provides read-only access to the authenticated principal without referencing ASP.NET Core types from domain code.
/// </summary>
public interface ICurrentUserAccessor
{
    /// <summary>
    /// Stable subject identifier (for example OIDC sub claim) when authenticated; otherwise null.
    /// </summary>
    string? UserId { get; }
}
