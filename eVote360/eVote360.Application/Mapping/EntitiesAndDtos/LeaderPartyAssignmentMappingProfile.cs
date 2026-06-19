using AutoMapper;
using eVote360.Application.Dtos.LeaderPartyAssignment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class LeaderPartyAssignmentMappingProfile : Profile
    {
        public LeaderPartyAssignmentMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.LeaderPartyAssignment, LeaderPartyAssignmentDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.LeaderPartyAssignment, CreateLeaderPartyAssignmentDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.LeaderPartyAssignment, LeaderPartyAssignmentDetailDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.LeaderPartyAssignment, UserAssignmentInfo>()
                .ReverseMap();

            CreateMap<Domain.Entities.LeaderPartyAssignment, PartyAssignmentInfo>()
                .ReverseMap();
        }
    }
}
