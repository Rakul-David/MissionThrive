using MissionThrive.Arise.Domain.Entities;

namespace MissionThrive.Arise.Application.Interfaces;

public interface IRegistrationRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> MobileExistsAsync(string mobile, CancellationToken cancellationToken = default);

    Task AddAsync(Registration registration, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Registration>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Registration?> GetByIdAsync(long registrationId, CancellationToken cancellationToken = default);
}
