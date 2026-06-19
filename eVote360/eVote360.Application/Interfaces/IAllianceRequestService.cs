using eVote360.Application.Dtos.AllianceRequest;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface IAllianceRequestService : IGenericService<AllianceRequest>
    {
        
        Task<AllianceRequestDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<AllianceRequestDto>> GetAlliancesByPartyDtoAsync(int partyId);
        Task<(bool Success, string Message)> CreateAllianceRequestAsync(CreateAllianceRequestDto createDto);
        Task<(bool Success, string Message)> RespondAllianceRequestAsync(int id, RespondAllianceRequestDto respondDto);
        
       
        Task<IEnumerable<AllianceRequestDto>> GetApprovedAlliancesByPartyDtosAsync(int partyId);
        Task<IEnumerable<AllianceRequestDto>> GetPendingRequestsForPartyDtosAsync(int partyId);
        
        
        Task<IEnumerable<AllianceRequest>> GetPendingRequestsForPartyAsync(int partyId);
        Task<IEnumerable<AllianceRequest>> GetRequestsSentByPartyAsync(int partyId);
        Task<IEnumerable<AllianceRequest>> GetActiveAlliancesForPartyAsync(int partyId);
        Task<bool> CanCreateAllianceRequestAsync(int requestingPartyId, int requestedPartyId);
        Task<AllianceRequest> CreateAllianceRequestAsync(int requestingPartyId, int requestedPartyId);
        Task<bool> RespondToAllianceRequestAsync(int allianceRequestId, bool accept);
        
       
        Task<IEnumerable<AllianceRequest>> GetAlliancesByPartyAsync(int partyId);
        Task<bool> CanModifyAlliancesAsync();
        Task<(bool Success, string Message)> CreateAllianceRequestAsync(AllianceRequest alliance);
        Task<(bool Success, string Message)> RespondAllianceRequestAsync(int id, StateAlliance response, string comments);
        Task<(bool Success, string Message)> CancelAllianceRequestAsync(int id);
    }
}
