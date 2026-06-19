using AutoMapper;
using eVote360.Application.Dtos.ElectivePosition;
using eVote360.Application.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static eVote360.Application.Interfaces.IElectivePositionService;

namespace eVote360.Application.Services
{
    public class ElectivePositionService : GenericService<ElectivePosition>, IElectivePositionService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly ICandidatePartyRepository _candidatePartyRepository;
        private readonly IElectionPositionRepository _electionPositionRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly IMapper _mapper;

        public ElectivePositionService(
            IGenericRepository<ElectivePosition> repository,
            IElectionRepository electionRepository,
            ICandidatePartyRepository candidatePartyRepository,
            IElectionPositionRepository electionPositionRepository,
            IPoliticalPartyRepository politicalPartyRepository,
            IMapper mapper)
            : base(repository)
        {
            _electionRepository = electionRepository;
            _candidatePartyRepository = candidatePartyRepository;
            _electionPositionRepository = electionPositionRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _mapper = mapper;
        }

      
        public async Task<ElectivePositionDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;
                
            return _mapper.Map<ElectivePositionDto>(entity);
        }

        public async Task<IEnumerable<ElectivePositionDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ElectivePositionDto>>(entities);
        }

        public async Task<(bool Success, string Message, ElectivePositionDto Position)> CreatePositionDtoAsync(CreateElectivePositionDto createDto)
        {
            if (createDto == null)
                return (false, "El DTO de creación no puede ser nulo", null);
            
            
            var position = _mapper.Map<ElectivePosition>(createDto);
            position.ActiveState = true; 
            
            
            var (Success, Message, Position) = await CreatePositionAsync(position);
            
           
            ElectivePositionDto positionDto = null;
            if (Success && Position != null)
            {
                positionDto = _mapper.Map<ElectivePositionDto>(Position);
            }
            
            return (Success, Message, positionDto);
        }

        public async Task<(bool Success, string Message)> UpdatePositionDtoAsync(UpdateElectivePositionDto updateDto)
        {
            if (updateDto == null)
                return (false, "El DTO de actualización no puede ser nulo");
            
            
            var position = _mapper.Map<ElectivePosition>(updateDto);
            
            
            return await UpdatePositionAsync(position);
        }

        public async Task<IEnumerable<ElectivePositionDto>> GetActivePositionsDtosAsync()
        {
            var entities = await GetActivePositionsAsync();
            return _mapper.Map<IEnumerable<ElectivePositionDto>>(entities);
        }
        
        
        public async Task<IEnumerable<ElectivePosition>> GetActivePositionsAsync()
        {
            return await _repository.FindAsync(p => p.ActiveState);
        }

        public async Task<bool> CanModifyPositionsAsync()
        {
            
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Inprogress);

           
            return activeElection == null;
        }

        public async Task<(bool Success, string Message, ElectivePosition Position)> CreatePositionAsync(ElectivePosition position)
        {
          
            if (!await CanModifyPositionsAsync())
                return (false, "No se pueden crear puestos electivos mientras hay una elección activa", null);

           
            if (string.IsNullOrWhiteSpace(position.Name))
                return (false, "El nombre del puesto electivo es obligatorio", null);

            if (string.IsNullOrWhiteSpace(position.Description))
                return (false, "La descripción del puesto electivo es obligatoria", null);

            
            var existingPosition = await _repository.FirstOrDefaultAsync(p =>
                p.Name.ToLower() == position.Name.ToLower());

            if (existingPosition != null)
                return (false, $"Ya existe un puesto electivo con el nombre '{position.Name}'", null);

            
            position.ActiveState = true;

           
            var createdPosition = await _repository.AddAsync(position);
            if (createdPosition == null)
                return (false, "Error al crear el puesto electivo", null);

            return (true, "Puesto electivo creado exitosamente", createdPosition);
        }

        public async Task<(bool Success, string Message)> UpdatePositionAsync(ElectivePosition position)
        {
            
            if (!await CanModifyPositionsAsync())
                return (false, "No se pueden editar puestos electivos mientras hay una elección activa");

           
            if (string.IsNullOrWhiteSpace(position.Name))
                return (false, "El nombre del puesto electivo es obligatorio");

            if (string.IsNullOrWhiteSpace(position.Description))
                return (false, "La descripción del puesto electivo es obligatoria");

            
            var existingPosition = await _repository.GetByIdAsync(position.Id);
            if (existingPosition == null)
                return (false, "El puesto electivo no existe");

          
            var duplicateName = await _repository.FirstOrDefaultAsync(p =>
                p.Name.ToLower() == position.Name.ToLower() &&
                p.Id != position.Id);

            if (duplicateName != null)
                return (false, $"Ya existe otro puesto electivo con el nombre '{position.Name}'");

            
            existingPosition.Name = position.Name;
            existingPosition.Description = position.Description;

            var updated = await _repository.UpdateAsync(existingPosition);
            if (!updated)
                return (false, "Error al actualizar el puesto electivo");

            return (true, "Puesto electivo actualizado exitosamente");
        }

        public async Task<(bool Success, string Message)> SetPositionStatusAsync(int positionId, bool activeState)
        {
            
            if (!await CanModifyPositionsAsync())
                return (false, "No se pueden modificar puestos electivos mientras hay una elección activa");

            
            var position = await _repository.GetByIdAsync(positionId);
            if (position == null)
                return (false, "El puesto electivo no existe");

            if (!activeState)
            {
                var candidateAssignments = await _candidatePartyRepository.FindAsync(cp =>
                    cp.PositionId == positionId &&
                    cp.ActiveState);

                foreach (var assignment in candidateAssignments)
                {
                    assignment.ActiveState = false;
                    await _candidatePartyRepository.UpdateAsync(assignment);
                }
            }

            position.ActiveState = activeState;
            var updated = await _repository.UpdateAsync(position);

            if (!updated)
                return (false, "Error al actualizar el estado del puesto electivo");

            string action = activeState ? "activado" : "desactivado";
            return (true, $"Puesto electivo {action} exitosamente");
        }

        public async Task<bool> HasCandidatesAssignedAsync(int positionId)
        {
            var candidates = await _candidatePartyRepository.FindAsync(cp =>
                cp.PositionId == positionId &&
                cp.ActiveState);

            return candidates.Any();
        }

        public async Task<PositionStatistics> GetPositionStatisticsAsync(int positionId)
        {
            var position = await _repository.GetByIdAsync(positionId);
            if (position == null)
                return new PositionStatistics();

            var candidateAssignments = await _candidatePartyRepository.FindAsync(cp =>
                cp.PositionId == positionId);

           var activeCandidates = candidateAssignments.Count(cp => cp.ActiveState);

            var electionPositions = await _electionPositionRepository.FindAsync(ep =>
                ep.PositionId == positionId);

            var candidatesByParty = new Dictionary<string, int>();

            foreach (var assignment in candidateAssignments)
            {
                var party = await _politicalPartyRepository.GetByIdAsync(assignment.PartyId);
                if (party != null)
                {
                    string partyName = party.Name;
                    if (!candidatesByParty.ContainsKey(partyName))
                        candidatesByParty[partyName] = 0;

                    candidatesByParty[partyName]++;
                }
            }

            return new PositionStatistics
            {
                TotalCandidates = candidateAssignments.Count(),
                ActiveCandidates = activeCandidates,
                TotalElections = electionPositions.Count(),
                CandidatesByParty = candidatesByParty
            };
        }

        public override async Task<ElectivePosition> AddAsync(ElectivePosition position)
        {
            var (Success, _, Position) = await CreatePositionAsync(position);
            return Success ? Position : null;
        }

        public override async Task<bool> UpdateAsync(ElectivePosition position)
        {
            var (Success, _) = await UpdatePositionAsync(position);
            return Success;
        }

        public override async Task<bool> SetActiveStateAsync(int id, bool activeState)
        {
            var (Success, _) = await SetPositionStatusAsync(id, activeState);
            return Success;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            return await SetActiveStateAsync(id, false);
        }
    }
}
