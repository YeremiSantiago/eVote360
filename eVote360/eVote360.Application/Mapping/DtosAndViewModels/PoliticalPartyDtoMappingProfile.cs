using AutoMapper;
using eVote360.Application.Dtos.PoliticalParty;
using eVote360.Application.ViewModels.PoliticalParty;
using eVote360.Application; 

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class PoliticalPartyDtoMappingProfile : Profile
    {
        public PoliticalPartyDtoMappingProfile()
        {
            CreateMap<PoliticalPartyDto, PoliticalPartyViewModel>().ReverseMap();
            CreateMap<CreatePoliticalPartyDto, CreatePoliticalPartyViewModel>().ReverseMap();
            CreateMap<UpdatePoliticalPartyDto, EditPoliticalPartyViewModel>().ReverseMap();

            CreateMap<PoliticalPartyDto, EditPoliticalPartyViewModel>()
                .ForMember(dest => dest.CurrentLogoUrl, opt => opt.MapFrom(src => src.LogoUrl))
                .ForMember(dest => dest.NewLogo, opt => opt.Ignore())
                .ForMember(dest => dest.ChangeLogo, opt => opt.Ignore());

            CreateMap<PoliticalPartyDto, DropDownItem>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
        }
    }
}
