using AutoMapper;
using eVote360.Application.Dtos.Vote;
using eVote360.Application.ViewModels.Voting;
using static eVote360.Application.Interfaces.IVoteService;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class VoteDtoMappingProfile : Profile
    {
        public VoteDtoMappingProfile()
        {
            // DTO to ViewModel mappings
            CreateMap<VoteDto, CandidateSelectionViewModel>()
                .ReverseMap();

         
            CreateMap<AvailablePositionDto, PositionViewModel>()
                .ForMember(dest => dest.ElectionPositionId, opt => opt.MapFrom(src => src.Id))  
                .ForMember(dest => dest.PositionId, opt => opt.MapFrom(src => src.PositionId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.TotalCandidates, opt => opt.MapFrom(src => src.TotalCandidates))
                .ReverseMap();

            
            CreateMap<ElectionCandidateWithParty, VotingCandidateDto>()
                .ForMember(dest => dest.ElectionCandidateId, opt => opt.MapFrom(src => src.ElectionCandidateId))
                .ForMember(dest => dest.CandidateId, opt => opt.MapFrom(src => src.CandidateId))
                .ForMember(dest => dest.CandidateName, opt => opt.MapFrom(src => src.CandidateName))
                .ForMember(dest => dest.CandidatePhoto, opt => opt.MapFrom(src => src.CandidatePhoto))
                .ForMember(dest => dest.PartyId, opt => opt.MapFrom(src => src.PartyId))
                .ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src.PartyName))
                .ForMember(dest => dest.PartyAcronym, opt => opt.MapFrom(src => src.PartyAcronym))
                .ForMember(dest => dest.PartyLogo, opt => opt.MapFrom(src => src.PartyLogo));

            
            CreateMap<VotingCandidateDto, CandidateSelectionViewModel>()
                .ForMember(dest => dest.ElectionCandidateId, opt => opt.MapFrom(src => src.ElectionCandidateId))
                .ForMember(dest => dest.CandidateId, opt => opt.MapFrom(src => src.CandidateId))
                .ForMember(dest => dest.CandidateName, opt => opt.MapFrom(src => src.CandidateName))
                .ForMember(dest => dest.CandidatePhoto, opt => opt.MapFrom(src => src.CandidatePhoto))
                .ForMember(dest => dest.PartyId, opt => opt.MapFrom(src => src.PartyId))
                .ForMember(dest => dest.PartyName, opt => opt.MapFrom(src => src.PartyName))
                .ForMember(dest => dest.PartyAcronym, opt => opt.MapFrom(src => src.PartyAcronym))
                .ForMember(dest => dest.PartyLogo, opt => opt.MapFrom(src => src.PartyLogo));

            CreateMap<CreateVoteDto, IdentityValidationViewModel>()
                .ReverseMap();
        }
    }
}
