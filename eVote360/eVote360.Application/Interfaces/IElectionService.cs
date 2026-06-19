using eVote360.Application.Dtos.Election;
using eVote360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface IElectionService : IGenericService<Election>
    {
        
        Task<ElectionDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<ElectionDto>> GetAllDtosAsync();
        Task<ElectionDto> GetActiveElectionDtoAsync();
        Task<(bool Success, string Message, ElectionDto Election)> CreateElectionDtoAsync(CreateElectionDto createDto);
        Task<(bool Success, string Message)> UpdateElectionDtoAsync(UpdateElectionDto updateDto);
        Task<(bool Success, string Message)> StartElectionDtoAsync(ElectionActionDto actionDto);
        Task<(bool Success, string Message)> CompleteElectionDtoAsync(ElectionActionDto actionDto);
        Task<(bool Success, string Message)> CancelElectionDtoAsync(ElectionActionDto actionDto);
        Task<IEnumerable<ElectionResultDto>> GetElectionResultsDtoAsync(int electionId);
        Task<IEnumerable<ElectionResultDto>> GetResultsForPositionDtoAsync(int electionId, int positionId);
        Task<IEnumerable<ElectionDto>> GetElectionsByYearDtoAsync(int year);
        Task<ElectionYearSummaryDto> GetElectionYearSummaryDtoAsync(int year);
        
        
        Task<Election> GetActiveElectionAsync();
        Task<bool> HasActiveElectionAsync();
        Task<bool> FinalizeElectionAsync(int electionId);
        Task<(bool Success, string Message, Election Election)> CreateElectionAsync(Election election, List<int> selectedPositions);
        Task<IEnumerable<ElectionResult>> GetElectionResultsAsync(int electionId);
        Task<IEnumerable<Election>> GetElectionsByYearAsync(int year);
        Task<(bool CanCreate, string Message)> CanCreateElectionAsync();
        Task<bool> CanEditElectionAsync(int electionId);
        Task<bool> CanManageElectionPositionsAsync(int electionId);
        Task<bool> CanStartElectionAsync(int electionId);
        Task<bool> CanCompleteElectionAsync(int electionId);
        Task<bool> CanCancelElectionAsync(int electionId);
        Task<(bool Success, string Message)> UpdateElectionAsync(Election election);
        Task<(bool Success, string Message)> StartElectionAsync(int electionId, string comment);
        Task<(bool Success, string Message)> CompleteElectionAsync(int electionId, string comment);
        Task<(bool Success, string Message)> CancelElectionAsync(int electionId, string comment);
        Task<IEnumerable<ElectionResult>> GetResultsForPositionAsync(int electionId, int positionId);
        Task<List<int>> GetElectionYearsAsync();
        Task<ElectionStatistics> GetElectionStatisticsAsync(int electionId);


        public class ElectionResult
        {
            public int PositionId { get; set; }
            public string PositionName { get; set; }
            public List<CandidateResult> Results { get; set; }

            public class CandidateResult
            {
                public int CandidateId { get; set; }
                public string CandidateName { get; set; }
                public List<string> PartyNames { get; set; }
                public List<string> PartyAcronyms { get; set; }
                public int VoteCount { get; set; }
                public double Percentage { get; set; }
            }
        }
        public class ElectionStatistics
        {
            public int TotalParties { get; set; }
            public int TotalCandidates { get; set; }
            public int TotalVotes { get; set; }
            public int TotalPositions { get; set; }
        }
    }
}
