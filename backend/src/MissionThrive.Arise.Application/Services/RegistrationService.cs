using AutoMapper;
using Microsoft.Extensions.Options;
using MissionThrive.Arise.Application.Common;
using MissionThrive.Arise.Application.DTOs;
using MissionThrive.Arise.Application.Interfaces;
using MissionThrive.Arise.Domain.Entities;

namespace MissionThrive.Arise.Application.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _repository;
    private readonly IMapper _mapper;
    private readonly RegistrationSettings _settings;

    public RegistrationService(
        IRegistrationRepository repository,
        IMapper mapper,
        IOptions<RegistrationSettings> settings)
    {
        _repository = repository;
        _mapper = mapper;
        _settings = settings.Value;
    }

    public async Task<RegistrationResponseDto> RegisterAsync(RegistrationCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (await _repository.MobileExistsAsync(dto.MobileNumber, cancellationToken))
        {
            throw new DuplicateRegistrationException("mobileNumber", "This mobile number has already been registered.");
        }

        if (await _repository.EmailExistsAsync(dto.EmailAddress, cancellationToken))
        {
            throw new DuplicateRegistrationException("emailAddress", "This email address has already been registered.");
        }

        var registration = _mapper.Map<Registration>(dto);
        registration.CreatedDate = DateTime.UtcNow;

        registration.Engagements = dto.EngagementTypes
            .Select(engagement => new RegistrationEngagement
            {
                EngagementType = engagement,
                EngagementOther = engagement == RegistrationOptions.Other ? dto.EngagementOther : null
            })
            .ToList();

        await _repository.AddAsync(registration, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        var response = _mapper.Map<RegistrationResponseDto>(registration);
        response.RedirectUrl = _settings.RedirectUrl;
        return response;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => _repository.EmailExistsAsync(email, cancellationToken);

    public Task<bool> MobileExistsAsync(string mobile, CancellationToken cancellationToken = default)
        => _repository.MobileExistsAsync(mobile, cancellationToken);

    public async Task<IReadOnlyList<RegistrationListItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var registrations = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<RegistrationListItemDto>>(registrations);
    }

    public async Task<RegistrationDetailDto?> GetByIdAsync(long registrationId, CancellationToken cancellationToken = default)
    {
        var registration = await _repository.GetByIdAsync(registrationId, cancellationToken);
        return registration is null ? null : _mapper.Map<RegistrationDetailDto>(registration);
    }
}
