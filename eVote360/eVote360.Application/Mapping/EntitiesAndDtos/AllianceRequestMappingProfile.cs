using AutoMapper;
using eVote360.Application.Dtos.AllianceRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class AllianceRequestMappingProfile : Profile
    {
        public AllianceRequestMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.AllianceRequest, AllianceRequestDto>()
                
                .ForMember(dest => dest.RequestingPartyName, opt => opt.MapFrom(src => src.RequestingParty != null ? src.RequestingParty.Name : null))
                .ForMember(dest => dest.RequestingPartyAcronym, opt => opt.MapFrom(src => src.RequestingParty != null ? src.RequestingParty.Acronym : null))
                .ForMember(dest => dest.RequestedPartyName, opt => opt.MapFrom(src => src.RequestedParty != null ? src.RequestedParty.Name : null))
                .ForMember(dest => dest.RequestedPartyAcronym, opt => opt.MapFrom(src => src.RequestedParty != null ? src.RequestedParty.Acronym : null))
                .ReverseMap()
                
                .ForMember(dest => dest.RequestingParty, opt => opt.Ignore())
                .ForMember(dest => dest.RequestedParty, opt => opt.Ignore());

            CreateMap<Domain.Entities.AllianceRequest, CreateAllianceRequestDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.AllianceRequest, RespondAllianceRequestDto>()
                .ForMember(dest => dest.Response, opt => opt.MapFrom(src => src.StateAlliance))
                .ReverseMap()
                .ForMember(dest => dest.StateAlliance, opt => opt.MapFrom(src => src.Response));
        }
    }
}
