using AutoMapper;
using eVote360.Application.Dtos.Election;
using eVote360.Application.ViewModels.Election;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class ElectionDtoMappingProfile : Profile
    {
        public ElectionDtoMappingProfile()
        {
            // DTO to ViewModel mappings
            CreateMap<ElectionDto, ElectionViewModel>();
            
            CreateMap<ElectionDto, EditElectionViewModel>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? ""));
            
            CreateMap<ElectionDto, ElectionActionViewModel>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? ""))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => ""));


            CreateMap<CreateElectionViewModel, CreateElectionDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? ""))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date));

            CreateMap<EditElectionViewModel, UpdateElectionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? ""))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date));

            CreateMap<ElectionActionViewModel, ElectionActionDto>();
        }
    }
}
