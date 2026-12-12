namespace EduHub.Application.Auth;

/// <summary>Contains the Google ID token (the "credential" returned by Google Identity Services).</summary>
/// <param name="IdToken">The Google-issued ID token (a JWT).</param>
public sealed record GoogleLoginRequest(string IdToken);
