using AutoMapper;
using eVote360.Application.Dtos.LeaderPartyAssignment;
using eVote360.Application.ViewModels.LeaderParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class LeaderPartyAssignmentDtoMappingProfile : Profile
    {
        public LeaderPartyAssignmentDtoMappingProfile()
        {
            // DTO to ViewModel mappings
            CreateMap<LeaderPartyAssignmentDto, LeaderPartyAssignmentViewModel>()
                .ReverseMap();

            CreateMap<CreateLeaderPartyAssignmentDto, CreateLeaderPartyAssignmentViewModel>()
                .ReverseMap();
        }
    }
}
