using AutoMapper;
using eVote360.Application.Dtos.ElectivePosition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class ElectivePositionMappingProfile : Profile
    {
        public ElectivePositionMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.ElectivePosition, ElectivePositionDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.ElectivePosition, CreateElectivePositionDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.ElectivePosition, UpdateElectivePositionDto>()
                .ReverseMap();
        }
    }
}
