using AutoMapper;
using eVote360.Application.Dtos.Candidate;
using eVote360.Application.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;

namespace eVote360.Application.Services
{
    public class CandidateService : GenericService<Candidate>, ICandidateService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly ICandidatePartyRepository _candidatePartyRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly IElectivePositionRepository _electivePositionRepository;
        private readonly IMapper _mapper;

        public CandidateService(
            IGenericRepository<Candidate> repository,
            IElectionRepository electionRepository,
            ICandidatePartyRepository candidatePartyRepository,
            IPoliticalPartyRepository politicalPartyRepository,
            IElectivePositionRepository electivePositionRepository,
            IMapper mapper)
            : base(repository)
        {
            _electionRepository = electionRepository;
            _candidatePartyRepository = candidatePartyRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _electivePositionRepository = electivePositionRepository;
            _mapper = mapper;
        }

        public async Task<CandidateDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;
                
            var candidateDto = _mapper.Map<CandidateDto>(entity);
            
            var candidateParties = await _candidatePartyRepository.FindAsync(cp => cp.CandidateId == id);
            
            foreach (var cp in candidateParties)
            {
                var party = await _politicalPartyRepository.GetByIdAsync(cp.PartyId);
                if (party != null)
                {
                    string positionName = null;

                    if (cp.PositionId.HasValue && cp.PositionId.Value > 0)
                    {
                        var position = await _electivePositionRepository.GetByIdAsync(cp.PositionId.Value);
                        positionName = position?.Name;
                        
                        if (candidateDto.PositionId == null)
                        {
                            candidateDto.PositionId = cp.PositionId;
                            candidateDto.PositionName = positionName;
                        }
                    }
                    
                    candidateDto.Parties.Add(new CandidatePartyInfo
                    {
                        PartyId = party.Id,
                        PartyName = party.Name,
                        PartyAcronym = party.Acronym,
                        AssignedPositionId = (cp.PositionId.HasValue && cp.PositionId.Value > 0) ? cp.PositionId : null,
                        AssignedPositionName = positionName
                    });
                }
            }
            
            return candidateDto;
        }

        public async Task<IEnumerable<CandidateDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            var candidateDtos = new List<CandidateDto>();
            
            foreach (var entity in entities)
            {
                var candidateDto = await GetByIdDtoAsync(entity.Id);
                if (candidateDto != null)
                {
                    candidateDtos.Add(candidateDto);
                }
            }
            
            return candidateDtos;
        }

        public async Task<(bool Success, string Message, CandidateDto Candidate)> CreateCandidateDtoAsync(CreateCandidateDto createDto, string photoUrl)
        {
            if (createDto == null)
                return (false, "El DTO de creación no puede ser nulo", null);
            
            if (!await CanModifyCandidatesAsync())
                return (false, "No se pueden crear candidatos mientras hay una elección activa", null);
                
            var party = await _politicalPartyRepository.GetByIdAsync(createDto.PartyId);
            if (party == null || !party.ActiveState)
                return (false, "El partido político seleccionado no existe o está inactivo", null);
            
            var candidate = _mapper.Map<Candidate>(createDto);
            candidate.PhotoUrl = photoUrl;
            candidate.ActiveState = true; 
            
            var createdCandidate = await CreateCandidateForPartyAsync(candidate, createDto.PartyId);
            
            if (createdCandidate == null)
                return (false, "Error al crear el candidato", null);
                
            var candidateDto = await GetByIdDtoAsync(createdCandidate.Id);
            
            return (true, "Candidato creado exitosamente", candidateDto);
        }

        public async Task<(bool Success, string Message)> UpdateCandidateDtoAsync(UpdateCandidateDto updateDto, string photoUrl)
        {
            if (updateDto == null)
                return (false, "El DTO de actualización no puede ser nulo");
            
            if (!await CanModifyCandidatesAsync())
                return (false, "No se pueden editar candidatos mientras hay una elección activa");
                
            var existingCandidate = await _repository.GetByIdAsync(updateDto.Id);
            if (existingCandidate == null)
                return (false, "El candidato no existe");
                
            existingCandidate.FirstName = updateDto.FirstName;
            existingCandidate.LastName = updateDto.LastName;
            
            if (updateDto.ChangePhoto && !string.IsNullOrWhiteSpace(photoUrl))
            {
                existingCandidate.PhotoUrl = photoUrl;
            }
            
            existingCandidate.ActiveState = updateDto.ActiveState;
            var success = await _repository.UpdateAsync(existingCandidate);
            
            if (!success)
                return (false, "Error al actualizar el candidato");
                
            return (true, "Candidato actualizado exitosamente");
        }

        public async Task<IEnumerable<CandidateDto>> GetActiveCandidatesDtosAsync()
        {
            var entities = await GetActiveCandidatesAsync();
            var candidateDtos = new List<CandidateDto>();
            
            foreach (var entity in entities)
            {
                var candidateDto = await GetByIdDtoAsync(entity.Id);
                if (candidateDto != null)
                {
                    candidateDtos.Add(candidateDto);
                }
            }
            
            return candidateDtos;
        }

        public async Task<IEnumerable<CandidateDto>> GetCandidatesByPartyDtosAsync(int partyId)
        {
            var entities = await GetCandidatesByPartyAsync(partyId);
            var candidateDtos = new List<CandidateDto>();
            
            foreach (var entity in entities)
            {
                var candidateDto = await GetByIdDtoAsync(entity.Id);
                if (candidateDto != null)
                {
                    candidateDtos.Add(candidateDto);
                }
            }
            
            return candidateDtos;
        }

        public async Task<IEnumerable<CandidateDto>> GetCandidatesWithoutPositionDtosAsync(int partyId)
        {
            var entities = await GetCandidatesWithoutPositionAsync(partyId);
            var candidateDtos = new List<CandidateDto>();
            
            foreach (var entity in entities)
            {
                var candidateDto = await GetByIdDtoAsync(entity.Id);
                if (candidateDto != null)
                {
                    candidateDtos.Add(candidateDto);
                }
            }
            
            return candidateDtos;
        }

        
        public async Task<IEnumerable<Candidate>> GetActiveCandidatesByPartyAsync(int partyId)
        {
           
            var candidateParties = await _candidatePartyRepository.FindAsync(cp => 
                cp.PartyId == partyId && cp.ActiveState);

            if (!candidateParties.Any())
                return new List<Candidate>();

            var candidateIds = candidateParties.Select(cp => cp.CandidateId).Distinct().ToList();
            
        
            return await _repository.FindAsync(c => 
                candidateIds.Contains(c.Id) && c.ActiveState);
        }

       public async Task<IEnumerable<Candidate>> GetAvailableCandidatesForPartyAsync(int partyId)
        {
            var partyCandidates = await GetActiveCandidatesByPartyAsync(partyId);
            
            var availableCandidates = new List<Candidate>();

            foreach (var candidate in partyCandidates)
            {
               
                var hasPositionInParty = await _candidatePartyRepository.ExistsAsync(cp =>
                    cp.CandidateId == candidate.Id &&
                    cp.PartyId == partyId &&
                    cp.PositionId.HasValue &&
                    cp.PositionId.Value > 0 &&
                    cp.ActiveState);

                if (!hasPositionInParty)
                {
                    availableCandidates.Add(candidate);
                }
            }

            return availableCandidates;
        }

        public async Task<IEnumerable<Candidate>> GetActiveCandidatesAsync()
        {
            return await _repository.FindAsync(c => c.ActiveState);
        }

        public async Task<IEnumerable<Candidate>> GetCandidatesByPartyAsync(int partyId)
        {
        
            var candidateParties = await _candidatePartyRepository.FindAsync(cp => cp.PartyId == partyId);

            
            var candidateIds = candidateParties.Select(cp => cp.CandidateId).Distinct().ToList();

            if (!candidateIds.Any())
                return new List<Candidate>();

            return await _repository.FindAsync(c => candidateIds.Contains(c.Id));
        }

        public async Task<IEnumerable<Candidate>> GetCandidatesWithoutPositionAsync(int partyId)
        {
            return await GetAvailableCandidatesForPartyAsync(partyId);
        }

        public async Task<bool> CanModifyCandidatesAsync()
        {
            var activeElection = await _electionRepository.FindAsync(e => e.StateElection == StateElection.Inprogress);
            return !activeElection.Any();
        }

        public async Task<Candidate> CreateCandidateForPartyAsync(Candidate candidate, int partyId)
        {
            if (!await CanModifyCandidatesAsync())
                return null;

            var party = await _politicalPartyRepository.GetByIdAsync(partyId);
            if (party == null || !party.ActiveState)
                return null;

            candidate.ActiveState = true;

            var createdCandidate = await base.AddAsync(candidate);
            if (createdCandidate == null)
                return null;

            var candidateParty = new CandidateParty
            {
                CandidateId = createdCandidate.Id,
                PartyId = partyId,
                PositionId = null, 
                ActiveState = true
            };

            await _candidatePartyRepository.AddAsync(candidateParty);

            return createdCandidate;
        }

        public async Task<(bool Success, string Message)> SetCandidateStatusAsync(int id, bool activeState)
        {
            if (!await CanModifyCandidatesAsync())
                return (false, "No se pueden modificar candidatos mientras hay una elección activa");
                
            var candidate = await _repository.GetByIdAsync(id);
            if (candidate == null)
                return (false, "El candidato no existe");
                
            if (!activeState)
            {
                
                var candidateParties = await _candidatePartyRepository.FindAsync(cp => cp.CandidateId == id);
                foreach (var cp in candidateParties)
                {
                    cp.ActiveState = false;
                    await _candidatePartyRepository.UpdateAsync(cp);
                }
            }
            else
            {
               
                var candidateParties = await _candidatePartyRepository.FindAsync(cp => cp.CandidateId == id);
                foreach (var cp in candidateParties)
                {
                    
                    var party = await _politicalPartyRepository.GetByIdAsync(cp.PartyId);
                    if (party != null && party.ActiveState)
                    {
                        cp.ActiveState = true;
                        await _candidatePartyRepository.UpdateAsync(cp);
                    }
                }
            }
                
            candidate.ActiveState = activeState;
            var updated = await _repository.UpdateAsync(candidate);
                
            if (!updated)
                return (false, "Error al actualizar el estado del candidato");
                
            string action = activeState ? "activado" : "desactivado";
            return (true, $"Candidato {action} exitosamente");
        }

        public override async Task<Candidate> AddAsync(Candidate candidate)
        {
            throw new InvalidOperationException("No se puede crear un candidato sin asociarlo a un partido político. Utilice CreateCandidateForPartyAsync.");
        }

        public override async Task<bool> UpdateAsync(Candidate candidate)
        {
            if (!await CanModifyCandidatesAsync())
                return false;

            return await base.UpdateAsync(candidate);
        }

        public override async Task<bool> SetActiveStateAsync(int id, bool activeState)
        {
            var (Success, _) = await SetCandidateStatusAsync(id, activeState);
            return Success;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            if (!await CanModifyCandidatesAsync())
                return false;

            return await base.DeleteAsync(id);
        }
    }
}
