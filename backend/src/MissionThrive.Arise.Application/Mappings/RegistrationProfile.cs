using AutoMapper;
using MissionThrive.Arise.Application.DTOs;
using MissionThrive.Arise.Domain.Entities;

namespace MissionThrive.Arise.Application.Mappings;

public class RegistrationProfile : Profile
{
    public RegistrationProfile()
    {
        CreateMap<RegistrationCreateDto, Registration>()
            .ForMember(dest => dest.RegistrationId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Engagements, opt => opt.Ignore());

        CreateMap<Registration, RegistrationResponseDto>()
            .ForMember(dest => dest.RedirectUrl, opt => opt.Ignore());

        CreateMap<Registration, RegistrationListItemDto>();

        CreateMap<Registration, RegistrationDetailDto>()
            .ForMember(dest => dest.EngagementTypes,
                opt => opt.MapFrom(src => src.Engagements.Select(e => e.EngagementType).ToList()))
            .ForMember(dest => dest.EngagementOther,
                opt => opt.MapFrom(src => src.Engagements
                    .Where(e => e.EngagementOther != null)
                    .Select(e => e.EngagementOther)
                    .FirstOrDefault()));
    }
}
