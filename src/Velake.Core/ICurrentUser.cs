namespace Velake.Core;

/// <summary>Identifies the authenticated user for the current scope.</summary>
public interface ICurrentUser
{
    string Id { get; }
}
