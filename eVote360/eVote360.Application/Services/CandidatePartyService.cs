using AutoMapper;
using eVote360.Application.Dtos.CandidateParty;
using eVote360.Application.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static eVote360.Application.Interfaces.ICandidatePartyService;
using Microsoft.Extensions.Logging;

namespace eVote360.Application.Services
{
    public class CandidatePartyService : GenericService<CandidateParty>, ICandidatePartyService
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly IElectivePositionRepository _electivePositionRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly IAllianceRequestRepository _allianceRequestRepository;
        private readonly IMapper _mapper;
        private readonly ICandidateService _candidateService;
        private readonly ILogger<CandidatePartyService> _logger;

        public CandidatePartyService(
            IGenericRepository<CandidateParty> repository,
            ICandidateRepository candidateRepository,
            IPoliticalPartyRepository politicalPartyRepository,
            IElectivePositionRepository electivePositionRepository,
            IElectionRepository electionRepository,
            IAllianceRequestRepository allianceRequestRepository,
            IMapper mapper,
            ICandidateService candidateService,
            ILogger<CandidatePartyService> logger)
            : base(repository)
        {
            _candidateRepository = candidateRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _electivePositionRepository = electivePositionRepository;
            _electionRepository = electionRepository;
            _allianceRequestRepository = allianceRequestRepository;
            _mapper = mapper;
            _candidateService = candidateService;
            _logger = logger;
        }

        public async Task<IEnumerable<CandidateParty>> GetAssignmentsByPartyAsync(int partyId)
        {
            return await _repository.FindAsync(cp => cp.PartyId == partyId && cp.ActiveState);
        }

        public async Task<IEnumerable<CandidateParty>> GetAssignmentsByCandidateAsync(int candidateId)
        {
            return await _repository.FindAsync(cp => cp.CandidateId == candidateId && cp.ActiveState);
        }

        public async Task<bool> IsCandidateAssignedToPositionAsync(int candidateId, int partyId)
        {
            var assignment = await _repository.FirstOrDefaultAsync(cp =>
                cp.CandidateId == candidateId &&
                cp.PartyId == partyId &&
                cp.PositionId.HasValue &&
                cp.ActiveState);

            return assignment != null;
        }

        public async Task<bool> IsPositionOccupiedInPartyAsync(int positionId, int partyId)
        {
            var assignment = await _repository.FirstOrDefaultAsync(cp =>
                cp.PositionId.HasValue &&
                cp.PositionId.Value == positionId &&
                cp.PartyId == partyId &&
                cp.ActiveState);

            return assignment != null;
        }

        public async Task<bool> CanModifyAssignmentsAsync()
        {
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Inprogress);

            return activeElection == null;
        }

        public async Task<(bool CanAssign, string Message)> CanAssignCandidateToPositionAsync(int candidateId, int positionId, int partyId)
        {
            _logger?.LogDebug("CanAssignCandidateToPositionAsync called: candidateId={CandidateId}, positionId={PositionId}, partyId={PartyId}", candidateId, positionId, partyId);

            if (!await CanModifyAssignmentsAsync())
            {
                _logger?.LogInformation("Cannot modify assignments: active election present");
                return (false, "No se pueden modificar asignaciones mientras hay una elección activa");
            }

            var candidate = await _candidateRepository.GetByIdAsync(candidateId);
            if (candidate == null)
            {
                _logger?.LogWarning("Candidate not found: {CandidateId}", candidateId);
                return (false, "El candidato no existe");
            }

            if (!candidate.ActiveState)
            {
                _logger?.LogWarning("Candidate inactive: {CandidateId}", candidateId);
                return (false, "El candidato está inactivo");
            }

            if (positionId > 0)
            {
                var position = await _electivePositionRepository.GetByIdAsync(positionId);
                if (position == null)
                {
                    _logger?.LogWarning("Position not found: {PositionId}", positionId);
                    return (false, "El puesto electivo no existe");
                }

                if (!position.ActiveState)
                {
                    _logger?.LogWarning("Position inactive: {PositionId}", positionId);
                    return (false, "El puesto electivo está inactivo");
                }

                if (await IsPositionOccupiedInPartyAsync(positionId, partyId))
                {
                    _logger?.LogWarning("Position {PositionId} already occupied in party {PartyId}", positionId, partyId);
                    return (false, "Este puesto ya está ocupado por otro candidato en este partido");
                }
            }

            var party = await _politicalPartyRepository.GetByIdAsync(partyId);
            if (party == null)
            {
                _logger?.LogWarning("Party not found: {PartyId}", partyId);
                return (false, "El partido político no existe");
            }

            if (!party.ActiveState)
            {
                _logger?.LogWarning("Party inactive: {PartyId}", partyId);
                return (false, "El partido político está inactivo");
            }

            bool isFromThisParty = await _repository.ExistsAsync(cp =>
                cp.CandidateId == candidateId &&
                cp.PartyId == partyId);

            if (isFromThisParty)
            {
                
                if (positionId > 0 && await IsCandidateAssignedToPositionAsync(candidateId, partyId))
                {
                    _logger?.LogWarning("Candidate {CandidateId} already has a position in party {PartyId}", candidateId, partyId);
                    return (false, "Este candidato ya está asignado a un puesto dentro del partido");
                }
            }
            else
            {
               
                var originalAssignment = await _repository.FirstOrDefaultAsync(cp =>
                    cp.CandidateId == candidateId &&
                    cp.ActiveState);

                if (originalAssignment == null)
                {
                    _logger?.LogWarning("Candidate {CandidateId} has no original assignment (not found in any party)", candidateId);
                    return (false, "El candidato no pertenece a ningún partido");
                }

                int originalPartyId = originalAssignment.PartyId;

          
                var alliance = await _allianceRequestRepository.FirstOrDefaultAsync(a =>
                    ((a.RequestingPartyId == partyId && a.RequestedPartyId == originalPartyId) ||
                     (a.RequestingPartyId == originalPartyId && a.RequestedPartyId == partyId)) &&
                    a.StateAlliance == StateAlliance.Accepted);

                if (alliance == null)
                {
                    _logger?.LogWarning("No accepted alliance between party {PartyId} and original party {OriginalPartyId}", partyId, originalPartyId);
                    return (false, "No existe una alianza con el partido al que pertenece este candidato");
                }

               
                var originalPosition = await _repository.FirstOrDefaultAsync(cp =>
                    cp.CandidateId == candidateId &&
                    cp.PartyId == originalPartyId &&
                    cp.ActiveState &&
                    cp.PositionId.HasValue);

                if (originalPosition != null)
                {
                    if (positionId > 0 && originalPosition.PositionId.Value != positionId)
                    {
                        _logger?.LogWarning("Candidate {CandidateId} original position ({OriginalPos}) differs from requested ({RequestedPos})", candidateId, originalPosition.PositionId.Value, positionId);
                        return (false, "El candidato debe aspirar al mismo puesto electivo que en su partido de origen");
                    }
                }
               
                var alreadyInThisParty = await _repository.ExistsAsync(cp =>
                    cp.CandidateId == candidateId &&
                    cp.PartyId == partyId &&
                    cp.ActiveState &&
                    cp.PositionId.HasValue &&
                    cp.PositionId.Value > 0);

                if (alreadyInThisParty)
                {
                    _logger?.LogWarning("Candidate {CandidateId} is already assigned to a position in party {PartyId}", candidateId, partyId);
                    return (false, "Este candidato ya está asignado a un puesto en este partido");
                }
            }

            _logger?.LogDebug("Candidate {CandidateId} CAN be assigned to position {PositionId} in party {PartyId}", candidateId, positionId, partyId);
            return (true, "El candidato puede ser asignado al puesto");
        }

        public async Task<(bool Success, string Message, CandidateParty Assignment)> AssignCandidateToPositionAsync(int candidateId, int positionId, int partyId)
        {
            var (canAssign, message) = await CanAssignCandidateToPositionAsync(candidateId, positionId, partyId);
            if (!canAssign)
                return (false, message, null);

            var existingAssignment = await _repository.FirstOrDefaultAsync(cp =>
                cp.CandidateId == candidateId &&
                cp.PartyId == partyId &&
                cp.ActiveState);

            if (existingAssignment != null)
            {
                existingAssignment.PositionId = positionId > 0 ? positionId : null;
                var updated = await _repository.UpdateAsync(existingAssignment);

                if (!updated)
                    return (false, "Error al actualizar la asignación", null);

                return (true, "Asignación actualizada exitosamente", existingAssignment);
            }
            else
            {
                var assignment = new CandidateParty
                {
                    Id = 0,
                    CandidateId = candidateId,
                    PartyId = partyId,
                    PositionId = positionId > 0 ? positionId : null,
                    ActiveState = true
                };

                var created = await _repository.AddAsync(assignment);
                if (created == null)
                    return (false, "Error al crear la asignación", null);

                return (true, "Asignación creada exitosamente", created);
            }
        }

        public async Task<(bool Success, string Message)> RemoveAssignmentAsync(int assignmentId)
        {
            if (!await CanModifyAssignmentsAsync())
                return (false, "No se pueden eliminar asignaciones mientras hay una elección activa");

            var assignment = await _repository.GetByIdAsync(assignmentId);
            if (assignment == null)
                return (false, "La asignación no existe");

            if (assignment.PositionId.HasValue && assignment.PositionId.Value != 0)
            {
               
                assignment.PositionId = null;
                var updated = await _repository.UpdateAsync(assignment);

                if (!updated)
                    return (false, "Error al actualizar la asignación");

                return (true, "Asignación a puesto removida exitosamente");
            }

            var otherAssignments = await _repository.FindAsync(cp =>
                cp.CandidateId == assignment.CandidateId &&
                cp.Id != assignmentId &&
                cp.ActiveState);

            if (!otherAssignments.Any())
                return (false, "No se puede eliminar la única asignación de partido del candidato");

            var result = await _repository.DeleteAsync(assignmentId);
            if (!result)
                return (false, "Error al eliminar la asignación");

            return (true, "Asignación eliminada exitosamente");
        }

        public async Task<IEnumerable<CandidateWithParty>> GetAvailableCandidatesForAssignmentAsync(int partyId)
        {
            _logger?.LogDebug("GetAvailableCandidatesForAssignmentAsync called for partyId={PartyId}", partyId);
            
            var result = new List<CandidateWithParty>();

      
            var ownCandidates = await _candidateService.GetAvailableCandidatesForPartyAsync(partyId);
            var party = await _politicalPartyRepository.GetByIdAsync(partyId);
            
            _logger?.LogDebug("Found {Count} own candidates for party {PartyId}", ownCandidates.Count(), partyId);

            var seenCandidateIds = new HashSet<int>();
            foreach (var candidate in ownCandidates)
            {
                result.Add(new CandidateWithParty
                {
                    CandidateId = candidate.Id,
                    CandidateName = $"{candidate.FirstName} {candidate.LastName}",
                    OriginalPartyId = partyId,
                    OriginalPartyName = party?.Name ?? "Partido no encontrado",
                    IsFromAlliance = false,
                    CurrentPositionId = null
                });
                seenCandidateIds.Add(candidate.Id);
            }

           
            var alliances = await _allianceRequestRepository.FindAsync(a =>
                (a.RequestingPartyId == partyId || a.RequestedPartyId == partyId) &&
                a.StateAlliance == StateAlliance.Accepted);

            _logger?.LogDebug("Found {Count} accepted alliances for party {PartyId}", alliances.Count(), partyId);

            var alliedPartyIds = alliances
                .Select(a => a.RequestingPartyId == partyId ? a.RequestedPartyId : a.RequestingPartyId)
                .Where(id => id != partyId)
                .Distinct()
                .ToList();

            _logger?.LogDebug("Processing {Count} distinct allied party IDs: [{PartyIds}]", 
                alliedPartyIds.Count, string.Join(", ", alliedPartyIds));

            foreach (var alliedPartyId in alliedPartyIds)
            {
                _logger?.LogDebug("Processing allied party {AlliedPartyId}", alliedPartyId);
                
                var alliedParty = await _politicalPartyRepository.GetByIdAsync(alliedPartyId);
                if (alliedParty == null || !alliedParty.ActiveState)
                {
                    _logger?.LogWarning("Allied party {AlliedPartyId} not found or inactive", alliedPartyId);
                    continue;
                }

                
                var alliedCandidateParties = await _repository.FindAsync(cp =>
                    cp.PartyId == alliedPartyId &&
                    cp.ActiveState);

                _logger?.LogDebug("Found {Count} candidate-party relations for allied party {AlliedPartyId} ({PartyName})", 
                    alliedCandidateParties.Count(), alliedPartyId, alliedParty.Name);

             
                var candidatesWithPosition = alliedCandidateParties.Where(cp => cp.PositionId.HasValue && cp.PositionId.Value > 0).ToList();
                _logger?.LogDebug("Found {Count} candidates with position in allied party {AlliedPartyId}", 
                    candidatesWithPosition.Count, alliedPartyId);

                foreach (var candidateParty in candidatesWithPosition)
                {
                    if (seenCandidateIds.Contains(candidateParty.CandidateId))
                    {
                        _logger?.LogDebug("Skipping candidate {CandidateId} - already seen", candidateParty.CandidateId);
                        continue;
                    }

                    var candidate = await _candidateRepository.GetByIdAsync(candidateParty.CandidateId);
                    if (candidate == null || !candidate.ActiveState)
                    {
                        _logger?.LogDebug("Candidate {CandidateId} not found or inactive", candidateParty.CandidateId);
                        continue;
                    }

                   
                    var alreadyAssignedInOurParty = await _repository.ExistsAsync(cp =>
                        cp.CandidateId == candidate.Id &&
                        cp.PartyId == partyId &&
                        cp.PositionId.HasValue &&
                        cp.PositionId.Value > 0 &&
                        cp.ActiveState);

                    if (alreadyAssignedInOurParty)
                    {
                        _logger?.LogDebug("Candidate {CandidateId} already assigned to position in our party", candidate.Id);
                        continue;
                    }

                    result.Add(new CandidateWithParty
                    {
                        CandidateId = candidate.Id,
                        CandidateName = $"{candidate.FirstName} {candidate.LastName}",
                        OriginalPartyId = alliedPartyId,
                        OriginalPartyName = alliedParty.Name,
                        IsFromAlliance = true,
                        CurrentPositionId = candidateParty.PositionId
                    });

                    seenCandidateIds.Add(candidate.Id);
                    _logger?.LogDebug("Added candidate {CandidateId} ({CandidateName}) from allied party {AlliedPartyId} with position {PositionId}", 
                        candidate.Id, candidate.FirstName + " " + candidate.LastName, alliedPartyId, candidateParty.PositionId);
                }

               
                var candidatesWithoutPosition = alliedCandidateParties.Where(cp => !cp.PositionId.HasValue).ToList();
                _logger?.LogDebug("Found {Count} candidates without position in allied party {AlliedPartyId}", 
                    candidatesWithoutPosition.Count, alliedPartyId);

                foreach (var candidateParty in candidatesWithoutPosition)
                {
                    var cid = candidateParty.CandidateId;
                    if (seenCandidateIds.Contains(cid))
                    {
                        _logger?.LogDebug("Skipping candidate {CandidateId} - already seen", cid);
                        continue;
                    }

                    var candidate = await _candidateRepository.GetByIdAsync(cid);
                    if (candidate == null || !candidate.ActiveState)
                    {
                        _logger?.LogDebug("Candidate {CandidateId} not found or inactive", cid);
                        continue;
                    }

                    var alreadyAssignedInOurParty = await _repository.ExistsAsync(cp =>
                        cp.CandidateId == cid &&
                        cp.PartyId == partyId &&
                        cp.PositionId.HasValue &&
                        cp.PositionId.Value > 0 &&
                        cp.ActiveState);

                    if (alreadyAssignedInOurParty)
                    {
                        _logger?.LogDebug("Candidate {CandidateId} already assigned to position in our party", cid);
                        continue;
                    }

                    result.Add(new CandidateWithParty
                    {
                        CandidateId = candidate.Id,
                        CandidateName = $"{candidate.FirstName} {candidate.LastName}",
                        OriginalPartyId = alliedPartyId,
                        OriginalPartyName = alliedParty.Name,
                        IsFromAlliance = true,
                        CurrentPositionId = null
                    });

                    seenCandidateIds.Add(cid);
                    _logger?.LogDebug("Added candidate {CandidateId} ({CandidateName}) from allied party {AlliedPartyId} without position", 
                        cid, candidate.FirstName + " " + candidate.LastName, alliedPartyId);
                }
            }

            _logger?.LogDebug("GetAvailableCandidatesForAssignmentAsync returning {Count} total candidates for party {PartyId}", 
                result.Count, partyId);

            return result.OrderBy(c => c.IsFromAlliance).ThenBy(c => c.CandidateName);
        }

        public async Task<IEnumerable<CandidatePositionInfo>> GetCandidatePositionInfoAsync(int partyId)
        {
            var assignments = await _repository.FindAsync(cp =>
                cp.PartyId == partyId &&
                cp.PositionId.HasValue &&
                cp.ActiveState);

            var result = new List<CandidatePositionInfo>();

            foreach (var assignment in assignments)
            {
                var candidate = await _candidateRepository.GetByIdAsync(assignment.CandidateId);
                if (candidate == null)
                    continue;

                ElectivePosition position = null;
                if (assignment.PositionId.HasValue)
                {
                    position = await _electivePositionRepository.GetByIdAsync(assignment.PositionId.Value);
                    if (position == null)
                        continue;
                }
                else
                {
                    continue;
                }

                var party = await _politicalPartyRepository.GetByIdAsync(assignment.PartyId);
                if (party == null)
                    continue;

                result.Add(new CandidatePositionInfo
                {
                    AssignmentId = assignment.Id,
                    CandidateId = candidate.Id,
                    CandidateName = $"{candidate.FirstName} {candidate.LastName}",
                    PositionId = position.Id,
                    PositionName = position.Name,
                    PartyId = party.Id,
                    PartyName = party.Name,
                    PartyAcronym = party.Acronym
                });
            }

            return result;
        }

        public async Task<IEnumerable<CandidatePartyDto>> GetAssignmentsByPartyDtoAsync(int partyId)
        {
           var assignments = await _repository.FindAsync(cp =>
                cp.PartyId == partyId && cp.ActiveState);

            var dtos = new List<CandidatePartyDto>();

            foreach (var assignment in assignments)
            {
                var dto = _mapper.Map<CandidatePartyDto>(assignment);

                if (assignment.CandidateId > 0)
                {
                    var candidate = await _candidateRepository.GetByIdAsync(assignment.CandidateId);
                    if (candidate != null)
                    {
                        dto.CandidateName = $"{candidate.FirstName} {candidate.LastName}";
                    }
                }

                if (assignment.PartyId > 0)
                {
                    var party = await _politicalPartyRepository.GetByIdAsync(assignment.PartyId);
                    if (party != null)
                    {
                        dto.PartyName = party.Name;
                        dto.PartyAcronym = party.Acronym;
                    }
                }

                if (assignment.PositionId.HasValue && assignment.PositionId.Value > 0)
                {
                    var position = await _electivePositionRepository.GetByIdAsync(assignment.PositionId.Value);
                    if (position != null)
                    {
                        dto.PositionName = position.Name;
                    }
                }
                else
                {
                    dto.PositionName = "Sin puesto asignado";
                }

                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task<(bool Success, string Message, CandidatePartyDto Assignment)> CreateCandidatePartyDtoAsync(CreateCandidatePartyDto createDto)
        {
            _logger?.LogDebug("CreateCandidatePartyDtoAsync called: {@CreateDto}", createDto);

            if (createDto == null)
            {
                _logger?.LogWarning("CreateDto is null");
                return (false, "Los datos de la asignación no pueden ser nulos", null);
            }

            if (!await CanModifyAssignmentsAsync())
            {
                _logger?.LogInformation("Cannot create assignment: active election present");
                return (false, "No se pueden asignar candidatos mientras hay una elección activa", null);
            }

            var (canAssign, canAssignMsg) = await CanAssignCandidateToPositionAsync(
                createDto.CandidateId,
                createDto.PositionId ?? 0,
                createDto.PartyId);

            _logger?.LogDebug("CanAssign result: {CanAssign} - {Msg}", canAssign, canAssignMsg);

            if (!canAssign)
            {
                _logger?.LogWarning("Cannot create assignment: {Msg}", canAssignMsg);
                return (false, canAssignMsg, null);
            }

            var (success, assignMsg, assignment) = await AssignCandidateToPositionAsync(
                createDto.CandidateId,
                createDto.PositionId ?? 0,
                createDto.PartyId);

            if (!success || assignment == null)
            {
                _logger?.LogError("AssignCandidateToPositionAsync failed: {AssignMsg}", assignMsg);
                return (false, assignMsg ?? "Error al crear la asignación", null);
            }

            var dto = _mapper.Map<CandidatePartyDto>(assignment);
            var candidate = await _candidateRepository.GetByIdAsync(assignment.CandidateId);
            if (candidate != null)
                dto.CandidateName = $"{candidate.FirstName} {candidate.LastName}";

            var party = await _politicalPartyRepository.GetByIdAsync(assignment.PartyId);
            if (party != null)
            {
                dto.PartyName = party.Name;
                dto.PartyAcronym = party.Acronym;
            }

            if (assignment.PositionId.HasValue)
            {
                var position = await _electivePositionRepository.GetByIdAsync(assignment.PositionId.Value);
                if (position != null)
                    dto.PositionName = position.Name;
            }

            _logger?.LogInformation("Assignment created successfully Id={AssignmentId}", assignment.Id);
            return (true, "Asignación creada exitosamente", dto);
        }

        public async Task<(bool Success, string Message)> SetAssignmentStatusAsync(int id, bool activeState)
        {
            if (!await CanModifyAssignmentsAsync())
                return (false, "No se pueden modificar asignaciones mientras hay una elección activa");

            var assignment = await _repository.GetByIdAsync(id);
            if (assignment == null)
                return (false, "La asignación no existe");

            assignment.ActiveState = activeState;
            var updated = await _repository.UpdateAsync(assignment);

            if (!updated)
                return (false, "Error al actualizar el estado de la asignación");

            string action = activeState ? "activada" : "desactivada";
            return (true, $"Asignación {action} exitosamente");
        }

        public async Task<CandidatePartyDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;

            var dto = _mapper.Map<CandidatePartyDto>(entity);

            if (entity.CandidateId > 0)
            {
                var candidate = await _candidateRepository.GetByIdAsync(entity.CandidateId);
                if (candidate != null)
                {
                    dto.CandidateName = $"{candidate.FirstName} {candidate.LastName}";
                }
            }

            if (entity.PartyId > 0)
            {
                var party = await _politicalPartyRepository.GetByIdAsync(entity.PartyId);
                if (party != null)
                {
                    dto.PartyName = party.Name;
                    dto.PartyAcronym = party.Acronym;
                }
            }

            if (entity.PositionId.HasValue && entity.PositionId.Value > 0)
            {
                var position = await _electivePositionRepository.GetByIdAsync(entity.PositionId.Value);
                if (position != null)
                {
                    dto.PositionName = position.Name;
                }
            }

            return dto;
        }

        public async Task<IEnumerable<CandidatePartyDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            var dtos = new List<CandidatePartyDto>();

            foreach (var entity in entities)
            {
                var dto = _mapper.Map<CandidatePartyDto>(entity);

                if (entity.CandidateId > 0)
                {
                    var candidate = await _candidateRepository.GetByIdAsync(entity.CandidateId);
                    if (candidate != null)
                    {
                        dto.CandidateName = $"{candidate.FirstName} {candidate.LastName}";
                    }
                }

                if (entity.PartyId > 0)
                {
                    var party = await _politicalPartyRepository.GetByIdAsync(entity.PartyId);
                    if (party != null)
                    {
                        dto.PartyName = party.Name;
                        dto.PartyAcronym = party.Acronym;
                    }
                }

                if (entity.PositionId.HasValue && entity.PositionId.Value > 0)
                {
                    var position = await _electivePositionRepository.GetByIdAsync(entity.PositionId.Value);
                    if (position != null)
                    {
                        dto.PositionName = position.Name;
                    }
                }

                dtos.Add(dto);
            }

            return dtos;
        }
    }
}
