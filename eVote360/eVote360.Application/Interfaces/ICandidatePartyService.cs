using eVote360.Application.Dtos.CandidateParty;
using eVote360.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface ICandidatePartyService : IGenericService<CandidateParty>
    {
        
        Task<CandidatePartyDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<CandidatePartyDto>> GetAllDtosAsync();
        Task<IEnumerable<CandidatePartyDto>> GetAssignmentsByPartyDtoAsync(int partyId);
        Task<(bool Success, string Message, CandidatePartyDto Assignment)> CreateCandidatePartyDtoAsync(CreateCandidatePartyDto createDto);
        Task<(bool Success, string Message)> SetAssignmentStatusAsync(int id, bool activeState);
        
      
        Task<IEnumerable<CandidateParty>> GetAssignmentsByPartyAsync(int partyId);
        Task<bool> IsCandidateAssignedToPositionAsync(int candidateId, int partyId);
        Task<bool> IsPositionOccupiedInPartyAsync(int positionId, int partyId);
        Task<(bool CanAssign, string Message)> CanAssignCandidateToPositionAsync(int candidateId, int positionId, int partyId);
        Task<bool> CanModifyAssignmentsAsync();
        Task<(bool Success, string Message, CandidateParty Assignment)> AssignCandidateToPositionAsync(int candidateId, int positionId, int partyId);
        Task<(bool Success, string Message)> RemoveAssignmentAsync(int assignmentId);
        Task<IEnumerable<CandidateWithParty>> GetAvailableCandidatesForAssignmentAsync(int partyId);
        Task<IEnumerable<CandidatePositionInfo>> GetCandidatePositionInfoAsync(int partyId);
        Task<IEnumerable<CandidateParty>> GetAssignmentsByCandidateAsync(int candidateId);
        
       
        public class CandidateWithParty
        {
            public int CandidateId { get; set; }
            public string CandidateName { get; set; }
            public int OriginalPartyId { get; set; }
            public string OriginalPartyName { get; set; }
            public bool IsFromAlliance { get; set; }
            public int? CurrentPositionId { get; set; }
        }
        
        public class CandidatePositionInfo
        {
            public int AssignmentId { get; set; }
            public int CandidateId { get; set; }
            public string CandidateName { get; set; }
            public int PositionId { get; set; }
            public string PositionName { get; set; }
            public int PartyId { get; set; }
            public string PartyName { get; set; }
            public string PartyAcronym { get; set; }
        }
    }
}
