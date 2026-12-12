namespace EduHub.Application.Auth;

/// <summary>Configuration for Google sign-in (section <c>Google</c>).</summary>
public sealed class GoogleAuthOptions
{
    /// <summary>Gets or sets the OAuth "Web application" client id. Google sign-in is disabled when empty.</summary>
    public string ClientId { get; set; } = string.Empty;
}
