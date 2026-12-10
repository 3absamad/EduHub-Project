using System.Security.Claims;
using EduHub.Application.Auth;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Auth;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace EduHub.UnitTests;

/// <summary>
/// Unit tests for JWT access token generation in <see cref="TokenService"/>.
/// </summary>
public class TokenServiceTests
{
    private readonly TokenService _sut = new(Options.Create(new JwtOptions
    { Issuer = "EduHub", Audience = "Clients", Key = "unit-test-key-with-more-than-32-bytes!!", ExpiryMinutes = 30 }));

    /// <summary>
    /// Verifies that generated JWT tokens include the user identifier, email, and all assigned role claims.
    /// </summary>
    [Fact]
    public void Token_contains_id_email_and_all_roles()
    {
        var user = new User { Id = 7, Email = "a@test.com", FirstName = "A", LastName = "B" };

        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(_sut.CreateToken(user, ["Student", "Instructor"]));

        jwt.Claims.Single(c => c.Type == ClaimTypes.NameIdentifier).Value.Should().Be("7");
        jwt.Claims.Single(c => c.Type == ClaimTypes.Email).Value.Should().Be("a@test.com");
        jwt.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).Should().BeEquivalentTo("Student", "Instructor");
    }

    /// <summary>
    /// Verifies that generated JWT tokens expire after the configured lifetime in minutes.
    /// </summary>
    [Fact]
    public void Token_expires_after_configured_minutes()
    {
        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(_sut.CreateToken(new User { Id = 1 }, ["Student"]));
        jwt.ValidTo.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(30), TimeSpan.FromSeconds(10));
    }
}