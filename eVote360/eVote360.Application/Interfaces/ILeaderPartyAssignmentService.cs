using eVote360.Application.Dtos.LeaderPartyAssignment;
using eVote360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface ILeaderPartyAssignmentService : IGenericService<LeaderPartyAssignment>
    {
        
        Task<LeaderPartyAssignmentDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<LeaderPartyAssignmentDto>> GetAllDtosAsync();
        Task<IEnumerable<LeaderPartyAssignmentDto>> GetLeaderAssignmentsDtosAsync();
        Task<(bool Success, string Message, LeaderPartyAssignmentDto Assignment)> CreateAssignmentDtoAsync(CreateLeaderPartyAssignmentDto createDto);

        
        Task<IEnumerable<LeaderPartyAssignment>> GetActiveAssignmentsAsync();
        Task<LeaderPartyAssignment> GetAssignmentByUserAndPartyAsync(int userId, int partyId);
        Task<bool> IsUserAssignedToAnyPartyAsync(int userId);
        Task<bool> CanModifyAssignmentsAsync();
        Task<(bool Success, string Message, LeaderPartyAssignment Assignment)> CreateAssignmentAsync(int userId, int partyId);
        Task<(bool Success, string Message)> RemoveAssignmentAsync(int assignmentId);
        Task<IEnumerable<LeaderAssignmentInfo>> GetLeaderAssignmentsInfoAsync();
        Task<bool> HasLeaderPartyAssignmentAsync(int userId);

        public class LeaderAssignmentInfo
        {
            public int AssignmentId { get; set; }
            public int UserId { get; set; }
            public string UserFullName { get; set; }
            public int PartyId { get; set; }
            public string PartyName { get; set; }
            public string PartyAcronym { get; set; }
            public DateTime AssignmentDate { get; set; }
        }
    }
}
