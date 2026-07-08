using MissionThrive.Arise.Application.DTOs;

namespace MissionThrive.Arise.Application.Interfaces;

public interface IRegistrationService
{
    Task<RegistrationResponseDto> RegisterAsync(RegistrationCreateDto dto, CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> MobileExistsAsync(string mobile, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RegistrationListItemDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RegistrationDetailDto?> GetByIdAsync(long registrationId, CancellationToken cancellationToken = default);
}
