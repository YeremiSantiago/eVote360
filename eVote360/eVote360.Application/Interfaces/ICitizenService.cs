using eVote360.Application.Dtos.Citizen;
using eVote360.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface ICitizenService : IGenericService<Citizen>
    {
        
        Task<CitizenDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<CitizenDto>> GetAllDtosAsync();
        Task<(bool Success, string Message, CitizenDto Citizen)> CreateCitizenDtoAsync(CreateCitizenDto createDto);
        Task<(bool Success, string Message)> UpdateCitizenDtoAsync(UpdateCitizenDto updateDto);
        
        
        Task<bool> ExistsByDocumentIdAsync(string documentId, int? excludeId = null);
        Task<bool> CanModifyCitizensAsync();
        Task<(bool Success, string Message, Citizen Citizen)> CreateCitizenAsync(Citizen citizen);
        Task<(bool Success, string Message)> UpdateCitizenAsync(Citizen citizen);
        Task<(bool Success, string Message)> SetCitizenStatusAsync(int citizenId, bool activeState);
        Task<(bool CanVote, string Message)> CanCitizenVoteAsync(string documentId);
        Task<Citizen> GetByDocumentIdAsync(string documentId);
        Task<bool> HasVotedInActiveElectionAsync(int citizenId);
        Task<CitizenVotingStats> GetCitizenVotingStatsAsync(int citizenId);
        Task<Citizen> GetCitizenByIdCardAsync(string idCard);

        public class CitizenVotingStats
        {
            public int TotalVotes { get; set; }
            public int ElectionsParticipated { get; set; }
            public DateTime? LastVoteDate { get; set; }
            public List<ElectionParticipation> ElectionHistory { get; set; }

            public class ElectionParticipation
            {
                public int ElectionId { get; set; }
                public string ElectionName { get; set; }
                public DateTime ElectionDate { get; set; }
                public int PositionsVoted { get; set; }
            }
        }
    }
}
