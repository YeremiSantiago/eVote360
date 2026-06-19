using AutoMapper;
using eVote360.Application.Dtos.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.User, UserDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.User, CreateUserDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.User, UpdateUserDto>()
                .ReverseMap();
        }
    }
}
