using AutoMapper;
using eVote360.Application.Dtos.Vote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.EntitiesAndDtos
{
    public class VoteMappingProfile : Profile
    {
        public VoteMappingProfile()
        {
            // Entity to DTO mappings
            CreateMap<Domain.Entities.Vote, VoteDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Vote, CreateVoteDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Vote, VoteSummaryDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Vote, VoteSummaryItemDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Vote, AvailablePositionDto>()
                .ReverseMap();

            CreateMap<Domain.Entities.Vote, VotingCandidateDto>()
                .ReverseMap();
        }
    }
}
