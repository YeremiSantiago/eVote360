using AutoMapper;
using eVote360.Application.Dtos.Citizen;
using eVote360.Application.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using static eVote360.Application.Interfaces.ICitizenService;

namespace eVote360.Application.Services
{
    public class CitizenService : GenericService<Citizen>, ICitizenService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly IVoteRepository _voteRepository;
        private readonly IElectionPositionRepository _electionPositionRepository;
        private readonly ICitizenRepository _citizenRepository;
        private readonly IMapper _mapper;

        public CitizenService(
            IGenericRepository<Citizen> repository,
            IElectionRepository electionRepository,
            IVoteRepository voteRepository,
            IElectionPositionRepository electionPositionRepository,
            ICitizenRepository citizenRepository,
            IMapper mapper)
            : base(repository)
        {
            _electionRepository = electionRepository;
            _voteRepository = voteRepository;
            _electionPositionRepository = electionPositionRepository;
            _citizenRepository = citizenRepository;
            _mapper = mapper;
        }

        

        public async Task<CitizenDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;
                
            return _mapper.Map<CitizenDto>(entity);
        }

        public async Task<IEnumerable<CitizenDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CitizenDto>>(entities);
        }

        public async Task<(bool Success, string Message, CitizenDto Citizen)> CreateCitizenDtoAsync(CreateCitizenDto createDto)
        {
            if (createDto == null)
                return (false, "El DTO de creación no puede ser nulo", null);
            
            
            var citizen = _mapper.Map<Citizen>(createDto);
            citizen.ActiveState = true; 
            
            
            var (success, message, createdCitizen) = await CreateCitizenAsync(citizen);
            
            
            CitizenDto citizenDto = null;
            if (success && createdCitizen != null)
            {
                citizenDto = _mapper.Map<CitizenDto>(createdCitizen);
            }
            
            return (success, message, citizenDto);
        }

        public async Task<(bool Success, string Message)> UpdateCitizenDtoAsync(UpdateCitizenDto updateDto)
        {
            if (updateDto == null)
                return (false, "El DTO de actualización no puede ser nulo");
            
            
            var citizen = _mapper.Map<Citizen>(updateDto);
            
            
            return await UpdateCitizenAsync(citizen);
        }

        
        public async Task<bool> ExistsByDocumentIdAsync(string documentId, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(documentId))
                return false;

            var citizen = await _repository.FirstOrDefaultAsync(c =>
                c.IdCard.ToLower() == documentId.ToLower() &&
                (excludeId == null || c.Id != excludeId));

            return citizen != null;
        }

        public async Task<bool> CanModifyCitizensAsync()
        {
           
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Inprogress);

            
            return activeElection == null;
        }

        public async Task<(bool Success, string Message, Citizen Citizen)> CreateCitizenAsync(Citizen citizen)
        {
            
            if (!await CanModifyCitizensAsync())
                return (false, "No se pueden crear ciudadanos mientras hay una elección activa", null);

            
            if (string.IsNullOrWhiteSpace(citizen.FirstName))
                return (false, "El nombre del ciudadano es obligatorio", null);

            if (string.IsNullOrWhiteSpace(citizen.LastName))
                return (false, "El apellido del ciudadano es obligatorio", null);

            if (string.IsNullOrWhiteSpace(citizen.Email))
                return (false, "El correo electrónico del ciudadano es obligatorio", null);

            if (string.IsNullOrWhiteSpace(citizen.IdCard))
                return (false, "El número de documento de identidad es obligatorio", null);

          
            if (await ExistsByDocumentIdAsync(citizen.IdCard))
                return (false, $"Ya existe un ciudadano con el documento de identidad '{citizen.IdCard}'", null);

            
            citizen.ActiveState = true;

            
            var createdCitizen = await _repository.AddAsync(citizen);
            if (createdCitizen == null)
                return (false, "Error al crear el ciudadano", null);

            return (true, "Ciudadano creado exitosamente", createdCitizen);
        }

        public async Task<(bool Success, string Message)> UpdateCitizenAsync(Citizen citizen)
        {
            
            if (!await CanModifyCitizensAsync())
                return (false, "No se pueden editar ciudadanos mientras hay una elección activa");

            
            if (string.IsNullOrWhiteSpace(citizen.FirstName))
                return (false, "El nombre del ciudadano es obligatorio");

            if (string.IsNullOrWhiteSpace(citizen.LastName))
                return (false, "El apellido del ciudadano es obligatorio");

            if (string.IsNullOrWhiteSpace(citizen.Email))
                return (false, "El correo electrónico del ciudadano es obligatorio");

            if (string.IsNullOrWhiteSpace(citizen.IdCard))
                return (false, "El número de documento de identidad es obligatorio");

            
            var existingCitizen = await _repository.GetByIdAsync(citizen.Id);
            if (existingCitizen == null)
                return (false, "El ciudadano no existe");

            
            if (await ExistsByDocumentIdAsync(citizen.IdCard, citizen.Id))
                return (false, $"Ya existe otro ciudadano con el documento de identidad '{citizen.IdCard}'");

            
            existingCitizen.FirstName = citizen.FirstName;
            existingCitizen.LastName = citizen.LastName;
            existingCitizen.Email = citizen.Email;
            existingCitizen.IdCard = citizen.IdCard;

            var updated = await _repository.UpdateAsync(existingCitizen);
            if (!updated)
                return (false, "Error al actualizar el ciudadano");

            return (true, "Ciudadano actualizado exitosamente");
        }

        public async Task<(bool Success, string Message)> SetCitizenStatusAsync(int citizenId, bool activeState)
        {
            
            if (!await CanModifyCitizensAsync())
                return (false, "No se pueden modificar ciudadanos mientras hay una elección activa");

            
            var citizen = await _repository.GetByIdAsync(citizenId);
            if (citizen == null)
                return (false, "El ciudadano no existe");

            
            citizen.ActiveState = activeState;
            var updated = await _repository.UpdateAsync(citizen);

            if (!updated)
                return (false, "Error al actualizar el estado del ciudadano");

            string action = activeState ? "activado" : "desactivado";
            return (true, $"Ciudadano {action} exitosamente");
        }

        public async Task<(bool CanVote, string Message)> CanCitizenVoteAsync(string documentId)
        {
            
            var citizen = await GetByDocumentIdAsync(documentId);
            if (citizen == null)
                return (false, "Ciudadano no encontrado");

            if (!citizen.ActiveState)
                return (false, "El ciudadano está inactivo y no puede votar");

            var activeElection = await _electionRepository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Inprogress);

            if (activeElection == null)
                return (false, "no hay ningún proceso electoral en estos momentos");

          
            bool hasVotedAll = await HasVotedInAllPositionsAsync(citizen.Id, activeElection.Id);
            if (hasVotedAll)
                return (false, "ya ha ejercido su derecho al voto");

            return (true, "El ciudadano puede votar");
        }

        public async Task<Citizen> GetByDocumentIdAsync(string documentId)
        {
            if (string.IsNullOrWhiteSpace(documentId))
                return null;

            return await _repository.FirstOrDefaultAsync(c =>
                c.IdCard.ToLower() == documentId.ToLower());
        }

        public async Task<bool> HasVotedInActiveElectionAsync(int citizenId)
        {
            
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Inprogress);

            if (activeElection == null)
                return false;

            
            var votes = await _voteRepository.FindAsync(v =>
                v.CitizenId == citizenId &&
                v.ElectionId == activeElection.Id);

            return votes.Any();
        }

        public async Task<Citizen> GetCitizenByIdCardAsync(string idCard)
        {
            if (string.IsNullOrWhiteSpace(idCard))
                return null;
                
           
            return await _citizenRepository.FirstOrDefaultAsync(c => 
                c.IdCard.ToLower() == idCard.ToLower());
        }

        public async Task<CitizenVotingStats> GetCitizenVotingStatsAsync(int citizenId)
        {
            
            var citizen = await _repository.GetByIdAsync(citizenId);
            if (citizen == null)
                return new CitizenVotingStats();

            
            var allVotes = await _voteRepository.FindAsync(v => v.CitizenId == citizenId);
            if (!allVotes.Any())
                return new CitizenVotingStats
                {
                    TotalVotes = 0,
                    ElectionsParticipated = 0,
                    ElectionHistory = new List<CitizenVotingStats.ElectionParticipation>()
                };

           
            var votesByElection = allVotes.GroupBy(v => v.ElectionId).ToList();

            
            var lastVoteDate = allVotes.Max(v => v.VoteDate);

            
            var electionHistory = new List<CitizenVotingStats.ElectionParticipation>();

            foreach (var electionGroup in votesByElection)
            {
                var electionId = electionGroup.Key;
                var election = await _electionRepository.GetByIdAsync(electionId);

                if (election != null)
                {
                    electionHistory.Add(new CitizenVotingStats.ElectionParticipation
                    {
                        ElectionId = electionId,
                        ElectionName = election.Name,
                        ElectionDate = election.Date,
                        PositionsVoted = electionGroup.Count()
                    });
                }
            }

            return new CitizenVotingStats
            {
                TotalVotes = allVotes.Count(),
                ElectionsParticipated = votesByElection.Count,
                LastVoteDate = lastVoteDate,
                ElectionHistory = electionHistory
            };
        }

        
        public override async Task<Citizen> AddAsync(Citizen citizen)
        {
            var (success, _, createdCitizen) = await CreateCitizenAsync(citizen);
            return success ? createdCitizen : null;
        }

        public override async Task<bool> UpdateAsync(Citizen citizen)
        {
            var (success, _) = await UpdateCitizenAsync(citizen);
            return success;
        }

        public override async Task<bool> SetActiveStateAsync(int id, bool activeState)
        {
            var (success, _) = await SetCitizenStatusAsync(id, activeState);
            return success;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            
            return await SetActiveStateAsync(id, false);
        }

       
        public override async Task<(IEnumerable<Citizen> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<Citizen, bool>> filter = null,
            Func<IQueryable<Citizen>, IOrderedQueryable<Citizen>> orderBy = null)
        {
            return await _repository.GetPageAsync(pageNumber, pageSize, filter, orderBy);
        }

        public async Task<bool> HasVotedInAllPositionsAsync(int citizenId, int electionId)
        {
            var electionPositions = await _electionPositionRepository.FindAsync(ep => ep.ElectionId == electionId);
            if (electionPositions == null || !electionPositions.Any())
                return false; 

            var votes = await _voteRepository.FindAsync(v =>
                v.CitizenId == citizenId &&
                v.ElectionId == electionId);

            var votedPositionIds = votes.Select(v => v.ElectionPositionId).Distinct().ToList();
            var requiredPositionIds = electionPositions.Select(ep => ep.Id).ToList();

            return requiredPositionIds.All(id => votedPositionIds.Contains(id));
        }
    }
}
