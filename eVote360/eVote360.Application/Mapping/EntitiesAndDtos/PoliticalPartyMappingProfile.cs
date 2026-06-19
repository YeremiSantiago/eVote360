using AutoMapper;
using eVote360.Application.Dtos.PoliticalParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class PoliticalPartyMappingProfile : Profile
    {
        public PoliticalPartyMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.PoliticalParty, PoliticalPartyDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.PoliticalParty, CreatePoliticalPartyDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.PoliticalParty, UpdatePoliticalPartyDto>()
                .ReverseMap();
        }
    }
}
