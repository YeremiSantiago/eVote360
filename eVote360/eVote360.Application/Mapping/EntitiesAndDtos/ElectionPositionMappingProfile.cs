using AutoMapper;
using eVote360.Application.Dtos.ElectionPosition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class ElectionPositionMappingProfile : Profile
    {
        public ElectionPositionMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.ElectionPosition, ElectionPositionDto>()
                .ReverseMap();
        }
    }
}
