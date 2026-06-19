using AutoMapper;
using eVote360.Application.Dtos.Candidate;
using eVote360.Application.ViewModels.Candidate;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class CandidateDtoMappingProfile : Profile
    {
        public CandidateDtoMappingProfile()
        {
            // DTO to ViewModel mappings
            CreateMap<CandidateDto, CandidateViewModel>()
                .ReverseMap();

            CreateMap<CreateCandidateDto, CreateCandidateViewModel>()
                .ReverseMap();

            CreateMap<UpdateCandidateDto, EditCandidateViewModel>()
                .ReverseMap();

          
            CreateMap<CandidateDto, EditCandidateViewModel>()
                .ForMember(dest => dest.CurrentPhotoUrl, opt => opt.MapFrom(src => src.PhotoUrl))
                .ForMember(dest => dest.NewPhoto, opt => opt.Ignore())
                .ForMember(dest => dest.ChangePhoto, opt => opt.MapFrom(src => false))
                .ReverseMap();

            
            CreateMap<CandidatePartyInfo, EditCandidateViewModel.CandidatePartyInfo>()
                .ReverseMap();
        }
    }
}
