using MissionThrive.Arise.Application.DTOs;

namespace MissionThrive.Arise.Application.Interfaces;

public interface IAuthService
{
    /// <summary>Validates admin credentials and returns a JWT, or null if invalid.</summary>
    LoginResponseDto? Login(LoginRequestDto request);
}
