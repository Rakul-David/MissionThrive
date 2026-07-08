using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using MissionThrive.Arise.Application.Common;
using MissionThrive.Arise.Application.DTOs;
using MissionThrive.Arise.Application.Interfaces;

namespace MissionThrive.Arise.Application.Services;

public class AuthService : IAuthService
{
    public const string AdminRole = "Admin";

    private readonly AdminSettings _admin;
    private readonly IJwtTokenGenerator _tokenGenerator;

    public AuthService(IOptions<AdminSettings> admin, IJwtTokenGenerator tokenGenerator)
    {
        _admin = admin.Value;
        _tokenGenerator = tokenGenerator;
    }

    public LoginResponseDto? Login(LoginRequestDto request)
    {
        var usernameMatches = FixedTimeEquals(request.Username?.Trim(), _admin.Username);
        var passwordMatches = FixedTimeEquals(request.Password, _admin.Password);

        // Evaluate both to avoid short-circuit timing differences.
        if (!(usernameMatches & passwordMatches))
        {
            return null;
        }

        var (token, expiresAtUtc) = _tokenGenerator.GenerateToken(_admin.Username, AdminRole);
        return new LoginResponseDto
        {
            Token = token,
            Username = _admin.Username,
            ExpiresAtUtc = expiresAtUtc
        };
    }

    private static bool FixedTimeEquals(string? a, string? b)
    {
        var bytesA = Encoding.UTF8.GetBytes(a ?? string.Empty);
        var bytesB = Encoding.UTF8.GetBytes(b ?? string.Empty);
        return CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(bytesA), SHA256.HashData(bytesB));
    }
}
