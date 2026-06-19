using AutoMapper;
using eVote360.Application.Dtos.AllianceRequest;
using eVote360.Application.ViewModels.AllianceRequest;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class AllianceRequestDtoMappingProfile : Profile
    {
        public AllianceRequestDtoMappingProfile()
        {
            // DTO to ViewModel mappings
            CreateMap<AllianceRequestDto, AllianceRequestViewModel>()
                .ReverseMap();

            CreateMap<CreateAllianceRequestDto, CreateAllianceRequestViewModel>()
                .ReverseMap();

            
            CreateMap<RespondAllianceRequestDto, RespondAllianceRequestViewModel>()
                .ForMember(dest => dest.ResponseComments, opt => opt.MapFrom(src => src.Comments));

            CreateMap<RespondAllianceRequestViewModel, RespondAllianceRequestDto>()
                .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.ResponseComments));
        }
    }
}
