using AutoMapper;
using eVote360.Application.Dtos.Citizen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class CitizenMappingProfile : Profile
    {
        public CitizenMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.Citizen, CitizenDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Citizen, CreateCitizenDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Citizen, UpdateCitizenDto>()
                .ReverseMap();
        }
    }
}
