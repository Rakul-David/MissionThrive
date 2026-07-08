using Microsoft.EntityFrameworkCore;
using MissionThrive.Arise.Application.Interfaces;
using MissionThrive.Arise.Domain.Entities;
using MissionThrive.Arise.Infrastructure.Persistence;

namespace MissionThrive.Arise.Infrastructure.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly AriseDbContext _context;

    public RegistrationRepository(AriseDbContext context)
    {
        _context = context;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => _context.Registrations
            .AsNoTracking()
            .AnyAsync(r => r.EmailAddress.ToLower() == email.ToLower(), cancellationToken);

    public Task<bool> MobileExistsAsync(string mobile, CancellationToken cancellationToken = default)
        => _context.Registrations
            .AsNoTracking()
            .AnyAsync(r => r.MobileNumber == mobile, cancellationToken);

    public async Task AddAsync(Registration registration, CancellationToken cancellationToken = default)
        => await _context.Registrations.AddAsync(registration, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public async Task<IReadOnlyList<Registration>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Registrations
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync(cancellationToken);

    public Task<Registration?> GetByIdAsync(long registrationId, CancellationToken cancellationToken = default)
        => _context.Registrations
            .AsNoTracking()
            .Include(r => r.Engagements)
            .FirstOrDefaultAsync(r => r.RegistrationId == registrationId, cancellationToken);
}
