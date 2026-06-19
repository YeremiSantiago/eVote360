using AutoMapper;
using eVote360.Application.Dtos.Election;
using eVote360.Application.Interfaces;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class ElectionResultDtoMappingProfile : Profile
    {
        public ElectionResultDtoMappingProfile()
        {
           
            CreateMap<IElectionService.ElectionResult, ElectionResultDto>()
                .ForMember(dest => dest.PositionId, opt => opt.MapFrom(src => src.PositionId))
                .ForMember(dest => dest.PositionName, opt => opt.MapFrom(src => src.PositionName))
                .ForMember(dest => dest.Results, opt => opt.MapFrom(src => src.Results));

           
            CreateMap<IElectionService.ElectionResult.CandidateResult, ElectionResultDto.CandidateResultDto>()
                .ForMember(dest => dest.CandidateId, opt => opt.MapFrom(src => src.CandidateId))
                .ForMember(dest => dest.CandidateName, opt => opt.MapFrom(src => src.CandidateName))
                .ForMember(dest => dest.PartyNames, opt => opt.MapFrom(src => src.PartyNames))
                .ForMember(dest => dest.PartyAcronyms, opt => opt.MapFrom(src => src.PartyAcronyms))
                .ForMember(dest => dest.VoteCount, opt => opt.MapFrom(src => src.VoteCount))
                .ForMember(dest => dest.Percentage, opt => opt.MapFrom(src => src.Percentage));
        }
    }
}
