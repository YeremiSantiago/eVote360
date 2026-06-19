using eVote360.Application.Dtos.Candidate;
using eVote360.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface ICandidateService : IGenericService<Candidate>
    {
        
        Task<CandidateDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<CandidateDto>> GetAllDtosAsync();
        Task<(bool Success, string Message, CandidateDto Candidate)> CreateCandidateDtoAsync(CreateCandidateDto createDto, string photoUrl);
        Task<(bool Success, string Message)> UpdateCandidateDtoAsync(UpdateCandidateDto updateDto, string photoUrl);
        Task<IEnumerable<CandidateDto>> GetActiveCandidatesDtosAsync();
        Task<IEnumerable<CandidateDto>> GetCandidatesByPartyDtosAsync(int partyId);
        Task<IEnumerable<CandidateDto>> GetCandidatesWithoutPositionDtosAsync(int partyId);
        
       
        Task<IEnumerable<Candidate>> GetActiveCandidatesAsync();
        Task<IEnumerable<Candidate>> GetCandidatesByPartyAsync(int partyId);
        Task<IEnumerable<Candidate>> GetCandidatesWithoutPositionAsync(int partyId);
        Task<bool> CanModifyCandidatesAsync();
        Task<Candidate> CreateCandidateForPartyAsync(Candidate candidate, int partyId);
        Task<(bool Success, string Message)> SetCandidateStatusAsync(int id, bool activeState);
        Task<IEnumerable<Candidate>> GetActiveCandidatesByPartyAsync(int partyId);
        Task<IEnumerable<Candidate>> GetAvailableCandidatesForPartyAsync(int partyId);
    }
}
