using eVote360.Application.Dtos.PoliticalParty;
using eVote360.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface IPoliticalPartyService : IGenericService<PoliticalParty>
    {
        
        Task<PoliticalPartyDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<PoliticalPartyDto>> GetAllDtosAsync();
        Task<(bool Success, string Message, PoliticalPartyDto Party)> CreatePartyDtoAsync(CreatePoliticalPartyDto createDto, string logoUrl);
        Task<(bool Success, string Message)> UpdatePartyDtoAsync(UpdatePoliticalPartyDto updateDto, string logoUrl);

        
        Task<IEnumerable<PoliticalPartyDto>> GetActivePartiesDtosAsync();
        Task<IEnumerable<PoliticalPartyDto>> FindPartiesByNameOrAcronymDtosAsync(string searchTerm);

        
        Task<IEnumerable<PoliticalParty>> GetActivePartiesAsync();
        Task<IEnumerable<PoliticalParty>> FindPartiesByNameOrAcronymAsync(string searchTerm);
        Task<bool> AcronymExistsAsync(string acronym, int? excludeId = null);
        Task<bool> CanModifyPartiesAsync();
        Task<(bool Success, string Message)> SetPartyStatusAsync(int id, bool activeState);
    }
}
