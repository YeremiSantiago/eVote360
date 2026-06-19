using AutoMapper;
using eVote360.Application.Dtos.CandidateParty;
using eVote360.Application.ViewModels.CandidateParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class CandidatePartyDtoMappingProfile : Profile
    {
        public CandidatePartyDtoMappingProfile()
        {
            CreateMap<CandidatePartyDto, CandidatePartyViewModel>().ReverseMap();
            CreateMap<CreateCandidatePartyDto, CreateCandidatePartyViewModel>().ReverseMap();
        }
    }
}
