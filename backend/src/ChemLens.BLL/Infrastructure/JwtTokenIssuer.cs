using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ChemLens.BLL.Infrastructure;

public sealed class JwtTokenIssuer : IJwtTokenIssuer
{
    private readonly string _issuer;
    private readonly string _audience;
    private readonly string _signingKey;
    private readonly TimeSpan _lifetime;

    public JwtTokenIssuer(
        string issuer,
        string audience,
        string signingKey,
        TimeSpan? lifetime = null)
    {
        _issuer = issuer;
        _audience = audience;
        _signingKey = signingKey;
        _lifetime = lifetime ?? TimeSpan.FromHours(2);
    }

    public AuthToken Issue(
        long userId,
        string username,
        string role,
        IReadOnlyCollection<string> permissions,
        long tokenVersion)
    {
        var expiresAt = DateTimeOffset.UtcNow.Add(_lifetime);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, username),
            new(ClaimTypes.Role, role),
            new("role", role),
            new("token_version", tokenVersion.ToString())
        };

        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_signingKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new AuthToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
