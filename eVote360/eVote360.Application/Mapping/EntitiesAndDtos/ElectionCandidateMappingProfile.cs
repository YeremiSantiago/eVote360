using AutoMapper;
using eVote360.Application.Dtos.ElectionCandidate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class ElectionCandidateMappingProfile : Profile
    {
        public ElectionCandidateMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.ElectionCandidate, ElectionCandidateDto>()
                .ReverseMap();
        }
    }
}
