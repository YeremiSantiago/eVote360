using eVote360.Application.Dtos.Vote;
using eVote360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface IVoteService : IGenericService<Vote>
    {
        
        Task<VoteDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<VoteDto>> GetAllDtosAsync();
        Task<(bool Success, string Message)> RegisterVoteDtoAsync(CreateVoteDto createDto);
        Task<IEnumerable<AvailablePositionDto>> GetAvailablePositionsForVotingDtoAsync(int citizenId);
        Task<IEnumerable<VotingCandidateDto>> GetCandidatesForPositionDtoAsync(int positionId);
        Task<VoteSummaryDto> GetVoteSummaryForCitizenDtoAsync(int citizenId, int electionId);
        
        
        Task<(bool CanVote, string Message)> CanCitizenVoteAsync(int citizenId, int electionId);
        Task<bool> HasCitizenVotedForPositionAsync(int citizenId, int electionId, int positionId);
        Task<(bool Success, string Message)> RegisterVoteAsync(Vote vote);
        Task<IEnumerable<ElectionPosition>> GetAvailablePositionsForVotingAsync(int citizenId);
        Task<IEnumerable<ElectionCandidateWithParty>> GetCandidatesForPositionAsync(int positionId);
        Task<VotingStatistics> GetVotingStatisticsAsync(int electionId);
        Task<int> GetTotalVotesForElectionAsync(int electionId);
        Task<int> GetTotalVotersForElectionAsync(int electionId);
        Task<IEnumerable<Vote>> GetVotesForCitizenInElectionAsync(int citizenId, int electionId);

        public class ElectionCandidateWithParty
        {
            public int ElectionCandidateId { get; set; }
            public int CandidateId { get; set; }
            public string CandidateName { get; set; }
            public string CandidatePhoto { get; set; }
            public int PartyId { get; set; }
            public string PartyName { get; set; }
            public string PartyAcronym { get; set; }
            public string PartyLogo { get; set; }
        }

        public class VotingStatistics
        {
            public int TotalVoters { get; set; }
            public int TotalVotesCast { get; set; }
            public double ParticipationPercentage { get; set; }
            public Dictionary<string, int> VotesByPosition { get; set; }
        }
    }
}
