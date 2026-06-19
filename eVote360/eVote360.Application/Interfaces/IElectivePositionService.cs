using eVote360.Application.Dtos.ElectivePosition;
using eVote360.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface IElectivePositionService : IGenericService<ElectivePosition>
    {
        
        Task<ElectivePositionDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<ElectivePositionDto>> GetAllDtosAsync();
        Task<(bool Success, string Message, ElectivePositionDto Position)> CreatePositionDtoAsync(CreateElectivePositionDto createDto);
        Task<(bool Success, string Message)> UpdatePositionDtoAsync(UpdateElectivePositionDto updateDto);
        Task<IEnumerable<ElectivePositionDto>> GetActivePositionsDtosAsync();
        
       
        Task<IEnumerable<ElectivePosition>> GetActivePositionsAsync();
        Task<bool> CanModifyPositionsAsync();
        Task<(bool Success, string Message, ElectivePosition Position)> CreatePositionAsync(ElectivePosition position);
        Task<(bool Success, string Message)> UpdatePositionAsync(ElectivePosition position);
        Task<(bool Success, string Message)> SetPositionStatusAsync(int positionId, bool activeState);
        Task<bool> HasCandidatesAssignedAsync(int positionId);
        Task<PositionStatistics> GetPositionStatisticsAsync(int positionId);
        
        public class PositionStatistics
        {
            public int TotalCandidates { get; set; }
            public int ActiveCandidates { get; set; }
            public int TotalElections { get; set; }
            public Dictionary<string, int> CandidatesByParty { get; set; }
        }
    }
}
