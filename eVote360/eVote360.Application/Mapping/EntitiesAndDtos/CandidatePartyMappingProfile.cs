using AutoMapper;
using eVote360.Application.Dtos.CandidateParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class CandidatePartyMappingProfile : Profile
    {
        public CandidatePartyMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.CandidateParty, CandidatePartyDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.CandidateParty, CreateCandidatePartyDto>()
                .ReverseMap();
        }
    }
}
