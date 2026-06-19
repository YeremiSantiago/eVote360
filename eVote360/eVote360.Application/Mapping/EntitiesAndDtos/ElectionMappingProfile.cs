using AutoMapper;
using eVote360.Application.Dtos.Election;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class ElectionMappingProfile : Profile
    {
        public ElectionMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.Election, ElectionDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Election, CreateElectionDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Election, UpdateElectionDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Election, ElectionActionDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Election, ElectionResultDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Election, ElectionYearSummaryDto>()
                .ReverseMap();
        }
    }
}
