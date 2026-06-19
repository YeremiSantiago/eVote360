using AutoMapper;
using eVote360.Application.Dtos.Election;
using eVote360.Application.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using static eVote360.Application.Interfaces.IElectionService;

namespace eVote360.Application.Services
{
    public class ElectionService : GenericService<Election>, IElectionService
    {
        private readonly IElectionPositionRepository _electionPositionRepository;
        private readonly IElectivePositionRepository _electivePositionRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly ICandidatePartyRepository _candidatePartyRepository;
        private readonly IVoteRepository _voteRepository;
        private readonly IElectionCandidateRepository _electionCandidateRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly IMapper _mapper;

        public ElectionService(
            IGenericRepository<Election> repository,
            IElectionPositionRepository electionPositionRepository,
            IElectivePositionRepository electivePositionRepository,
            IPoliticalPartyRepository politicalPartyRepository,
            ICandidatePartyRepository candidatePartyRepository,
            IVoteRepository voteRepository,
            IElectionCandidateRepository electionCandidateRepository,
            IElectionRepository electionRepository,
            IMapper mapper)
            : base(repository)
        {
            _electionPositionRepository = electionPositionRepository;
            _electivePositionRepository = electivePositionRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _candidatePartyRepository = candidatePartyRepository;
            _voteRepository = voteRepository;
            _electionCandidateRepository = electionCandidateRepository;
            _electionRepository = electionRepository;
            _mapper = mapper;
        }

        #region DTO Methods

        public async Task<ElectionDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;

            var dto = _mapper.Map<ElectionDto>(entity);

            
            var positions = await _electionPositionRepository.FindAsync(p => p.ElectionId == id);
            dto.TotalPositions = positions.Count();

            
            var electionCandidates = await _electionCandidateRepository.FindAsync(ec => ec.ElectionId == id);
            var participatingPartyIds = new HashSet<int>();
            foreach (var ec in electionCandidates)
            {
                var candidateParty = await _candidatePartyRepository.GetByIdAsync(ec.CandidatePartyId);
                if (candidateParty != null)
                {
                    participatingPartyIds.Add(candidateParty.PartyId);
                }
            }
            dto.TotalParties = participatingPartyIds.Count;

           
            var votes = await _voteRepository.FindAsync(v => v.ElectionId == id);
            dto.TotalVotes = votes.Count();

            
            var uniqueVoters = votes.Select(v => v.CitizenId).Distinct();
            dto.TotalVoters = uniqueVoters.Count();

            return dto;
        }

        public async Task<IEnumerable<ElectionDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            var dtos = new List<ElectionDto>();

            foreach (var entity in entities)
            {
                var dto = _mapper.Map<ElectionDto>(entity);

              
                var positions = await _electionPositionRepository.FindAsync(p => p.ElectionId == entity.Id);
                dto.TotalPositions = positions.Count();

               
                var electionCandidates = await _electionCandidateRepository.FindAsync(ec => ec.ElectionId == entity.Id);
                var participatingPartyIds = new HashSet<int>();
                foreach (var ec in electionCandidates)
                {
                    var candidateParty = await _candidatePartyRepository.GetByIdAsync(ec.CandidatePartyId);
                    if (candidateParty != null)
                    {
                        participatingPartyIds.Add(candidateParty.PartyId);
                    }
                }
                dto.TotalParties = participatingPartyIds.Count;

                
                var votes = await _voteRepository.FindAsync(v => v.ElectionId == entity.Id);
                dto.TotalVotes = votes.Count();

              
                var uniqueVoters = votes.Select(v => v.CitizenId).Distinct();
                dto.TotalVoters = uniqueVoters.Count();

                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task<ElectionDto> GetActiveElectionDtoAsync()
        {
            var entity = await GetActiveElectionAsync();
            if (entity == null)
                return null;

            return await GetByIdDtoAsync(entity.Id);
        }

        public async Task<(bool Success, string Message, ElectionDto Election)> CreateElectionDtoAsync(CreateElectionDto createDto)
        {
            if (createDto == null)
                return (false, "El DTO de creación no puede ser nulo", null);

            var (canCreate, message) = await CanCreateElectionAsync();
            if (!canCreate)
                return (false, message, null);

            var election = _mapper.Map<Election>(createDto);

          
            election.StateElection = StateElection.Pending;
            election.ActiveState = true;

            var (success, createMessage, createdElection) = await CreateElectionAsync(election);

            if (success && createdElection != null)
            {
                var dto = await GetByIdDtoAsync(createdElection.Id);
                return (true, createMessage, dto);
            }

            return (success, createMessage, null);
        }

        public async Task<(bool Success, string Message)> UpdateElectionDtoAsync(UpdateElectionDto updateDto)
        {
            if (updateDto == null)
                return (false, "El DTO de actualización no puede ser nulo");

            
            if (!await CanEditElectionAsync(updateDto.Id))
                return (false, "Esta elección no puede ser editada en su estado actual");

            
            var entity = await _repository.GetByIdAsync(updateDto.Id);
            if (entity == null)
                return (false, "La elección no existe");

            entity = _mapper.Map(updateDto, entity);

            
            var success = await _repository.UpdateAsync(entity);
            return success
                ? (true, "Elección actualizada exitosamente")
                : (false, "Error al actualizar la elección");
        }

        public async Task<(bool Success, string Message)> StartElectionDtoAsync(ElectionActionDto actionDto)
        {
            if (actionDto == null)
                return (false, "Datos de acción inválidos");

           
            return await StartElectionAsync(actionDto.Id, string.Empty);
        }

        public async Task<(bool Success, string Message)> CompleteElectionDtoAsync(ElectionActionDto actionDto)
        {
            if (actionDto == null)
                return (false, "Datos de acción inválidos");

            return await CompleteElectionAsync(actionDto.Id, string.Empty);
        }

        public async Task<(bool Success, string Message)> CancelElectionDtoAsync(ElectionActionDto actionDto)
        {
            if (actionDto == null)
                return (false, "Datos de acción inválidos");

            return await CancelElectionAsync(actionDto.Id, string.Empty);
        }

        public async Task<IEnumerable<ElectionResultDto>> GetElectionResultsDtoAsync(int electionId)
        {
            var results = await GetElectionResultsAsync(electionId);
            return _mapper.Map<IEnumerable<ElectionResultDto>>(results);
        }

        public async Task<IEnumerable<ElectionResultDto>> GetResultsForPositionDtoAsync(int electionId, int positionId)
        {
            var results = await GetResultsForPositionAsync(electionId, positionId);
            return _mapper.Map<IEnumerable<ElectionResultDto>>(results);
        }

        public async Task<IEnumerable<ElectionDto>> GetElectionsByYearDtoAsync(int year)
        {
            var entities = await GetElectionsByYearAsync(year);
            var dtos = new List<ElectionDto>();

            foreach (var entity in entities)
            {
                var dto = _mapper.Map<ElectionDto>(entity);

                
                var positions = await _electionPositionRepository.FindAsync(p => p.ElectionId == entity.Id);
                dto.TotalPositions = positions.Count();

                var votes = await _voteRepository.FindAsync(v => v.ElectionId == entity.Id);
                dto.TotalVotes = votes.Count();

                
                var uniqueVoters = votes.Select(v => v.CitizenId).Distinct();
                dto.TotalVoters = uniqueVoters.Count();

                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task<ElectionYearSummaryDto> GetElectionYearSummaryDtoAsync(int year)
        {
            
            var years = await GetElectionYearsAsync();
            if (!years.Any())
            {
                years.Add(DateTime.Now.Year);
            }

            year = year > 0 ? year : years.First();

            
            var elections = await GetElectionsByYearDtoAsync(year);

            
            var summary = new ElectionYearSummaryDto
            {
                SelectedYear = year,
                AvailableYears = years
            };

            
            foreach (var election in elections)
            {
                var stats = await GetElectionStatisticsAsync(election.Id);

                summary.Elections.Add(new ElectionYearSummaryDto.ElectionSummaryItemDto
                {
                    Id = election.Id,
                    Name = election.Name,
                    Date = election.Date,
                    TotalParties = stats.TotalParties,
                    TotalCandidates = stats.TotalCandidates,
                    TotalVotes = stats.TotalVotes,
                    State = election.StateElectionText,
                    IsActive = election.ActiveState
                });
            }

            return summary;
        }

        #endregion

        #region Original Methods

        public async Task<Election> GetActiveElectionAsync()
        {
            return await _electionRepository.FirstOrDefaultAsync(e => e.StateElection == StateElection.Inprogress && e.ActiveState);
        }

        public async Task<bool> HasActiveElectionAsync()
        {
            var activeElection = await GetActiveElectionAsync();
            return activeElection != null;
        }

        public async Task<bool> FinalizeElectionAsync(int electionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            if (election == null || election.StateElection != StateElection.Inprogress)
                return false;

            election.StateElection = StateElection.Completed;
            return await _repository.UpdateAsync(election);
        }

        
        public async Task<(bool Success, string Message, Election Election)> CreateElectionAsync(Election election)
        {
            if (await HasActiveElectionAsync())
                return (false, "Ya existe una elección activa en el sistema", null);

            var (canCreate, message) = await CanCreateElectionAsync();
            if (!canCreate)
                return (false, message, null);

            election.StateElection = StateElection.Pending;
            election.ActiveState = true;
            election.Description = election.Description ?? ""; 

            var createdElection = await _repository.AddAsync(election);
            if (createdElection == null)
                return (false, "Error al crear la elección", null);

         
            var activePositions = await _electivePositionRepository.FindAsync(p => p.ActiveState);
            foreach (var position in activePositions)
            {
                var electionPosition = new ElectionPosition
                {
                    Id = 0,
                    ElectionId = createdElection.Id,
                    PositionId = position.Id
                };

                var createdElectionPosition = await _electionPositionRepository.AddAsync(electionPosition);

              
                var candidateParties = await _candidatePartyRepository.FindAsync(cp =>
                    cp.PositionId.HasValue && cp.PositionId.Value == position.Id && cp.ActiveState);

                foreach (var cp in candidateParties)
                {
                    var electionCandidate = new ElectionCandidate
                    {
                        Id = 0,
                        ElectionId = createdElection.Id,
                        ElectionPositionId = createdElectionPosition.Id,
                        CandidatePartyId = cp.Id,
                        ActiveState = true
                    };

                    await _electionCandidateRepository.AddAsync(electionCandidate);
                }
            }

            return (true, "Elección creada exitosamente", createdElection);
        }

        public async Task<(bool Success, string Message, Election Election)> CreateElectionAsync(Election election, List<int> selectedPositions)
        {
            if (selectedPositions == null || !selectedPositions.Any())
                return await CreateElectionAsync(election);

            if (await HasActiveElectionAsync())
                return (false, "Ya existe una elección activa en el sistema", null);

            var pendingElection = await _repository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Pending && e.ActiveState);
            if (pendingElection != null)
                return (false, "Ya existe una elección pendiente en el sistema", null);

           
            var activeSelectedPositions = await _electivePositionRepository.FindAsync(p => p.ActiveState && selectedPositions.Contains(p.Id));
            if (activeSelectedPositions.Count() != selectedPositions.Distinct().Count())
                return (false, "Algunos de los puestos seleccionados no existen o no están activos", null);

           
            var activeParties = await _politicalPartyRepository.FindAsync(p => p.ActiveState);
            if (activeParties.Count() < 2)
                return (false, "No hay suficientes partidos políticos para realizar una elección.", null);

           
            var missingCandidatesMessages = new List<string>();
            foreach (var party in activeParties)
            {
                var partyCandidatePositions = await _candidatePartyRepository.FindAsync(cp =>
                    cp.PartyId == party.Id &&
                    cp.ActiveState &&
                    cp.PositionId.HasValue &&
                    selectedPositions.Contains(cp.PositionId.Value));

                var partyPositionIds = partyCandidatePositions.Select(cp => cp.PositionId.Value).Distinct().ToList();
                var missingPositions = selectedPositions.Where(sp => !partyPositionIds.Contains(sp)).ToList();

                if (missingPositions.Any())
                {
                    var positionNames = string.Join(", ", activeSelectedPositions.Where(p => missingPositions.Contains(p.Id)).Select(p => p.Name));
                    missingCandidatesMessages.Add($"El partido político {party.Name} ({party.Acronym}) no tiene candidatos registrados para los siguientes puestos electivos: {positionNames}.");
                }
            }

            if (missingCandidatesMessages.Any())
                return (false, string.Join(" ", missingCandidatesMessages), null);

           
            election.StateElection = StateElection.Pending;
            election.ActiveState = true;

            var createdElection = await _repository.AddAsync(election);
            if (createdElection == null)
                return (false, "Error al crear la elección", null);

            foreach (var positionId in selectedPositions.Distinct())
            {
                var electionPosition = new ElectionPosition
                {
                    Id = 0,
                    ElectionId = createdElection.Id,
                    PositionId = positionId
                };

                var createdElectionPosition = await _electionPositionRepository.AddAsync(electionPosition);

               
                var candidateParties = await _candidatePartyRepository.FindAsync(cp =>
                    cp.PositionId.HasValue && cp.PositionId.Value == positionId && cp.ActiveState);

                foreach (var cp in candidateParties)
                {
                    var electionCandidate = new ElectionCandidate
                    {
                        Id = 0,
                        ElectionId = createdElection.Id,
                        ElectionPositionId = createdElectionPosition.Id,
                        CandidatePartyId = cp.Id,
                        ActiveState = true
                    };

                    await _electionCandidateRepository.AddAsync(electionCandidate);
                }
            }

            return (true, "Elección creada exitosamente", createdElection);
        }

        public async Task<IEnumerable<ElectionResult>> GetElectionResultsAsync(int electionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            if (election == null)
                return new List<ElectionResult>();

            var positions = await _electionPositionRepository.FindAsync(ep => ep.ElectionId == electionId);

            var results = new List<ElectionResult>();

            foreach (var position in positions)
            {
                var positionResults = await GetResultsForPositionAsync(electionId, position.PositionId);
                results = results.Concat(positionResults).ToList();
            }

            return results;
        }

        public async Task<IEnumerable<Election>> GetElectionsByYearAsync(int year)
        {
            return await _repository.FindAsync(e => e.Date.Year == year);
        }

        public async Task<(bool CanCreate, string Message)> CanCreateElectionAsync()
        {
            if (await HasActiveElectionAsync())
                return (false, "Ya existe una elección activa en el sistema");

            var pendingElection = await _repository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Pending &&
                e.ActiveState);

            if (pendingElection != null)
                return (false, "Ya existe una elección pendiente en el sistema");

           
            var activePositions = await _electivePositionRepository.FindAsync(p => p.ActiveState);
            if (!activePositions.Any())
                return (false, "No hay puestos electivos activos para crear una elección");

            
            var activeParties = await _politicalPartyRepository.FindAsync(p => p.ActiveState);
            if (activeParties.Count() < 2)
                return (false, "No hay suficientes partidos políticos para realizar una elección.");

           
            var missingCandidatesMessages = new List<string>();
            
            foreach (var party in activeParties)
            {
                var partyCandidatePositions = await _candidatePartyRepository.FindAsync(cp =>
                    cp.PartyId == party.Id && 
                    cp.ActiveState && 
                    cp.PositionId.HasValue && 
                    cp.PositionId.Value > 0);

                var partyPositionIds = partyCandidatePositions.Select(cp => cp.PositionId.Value).Distinct().ToList();
                var missingPositions = activePositions.Where(p => !partyPositionIds.Contains(p.Id)).ToList();

                if (missingPositions.Any())
                {
                    var positionNames = string.Join(", ", missingPositions.Select(p => p.Name));
                    missingCandidatesMessages.Add($"El partido político {party.Name} ({party.Acronym}) no tiene candidatos registrados para los siguientes puestos electivos: {positionNames}.");
                }
            }

            if (missingCandidatesMessages.Any())
                return (false, string.Join(" ", missingCandidatesMessages));

            return (true, "Se puede crear una elección");
        }

        public async Task<bool> CanEditElectionAsync(int electionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            return election != null && election.StateElection == StateElection.Pending && election.ActiveState;
        }

        public async Task<bool> CanManageElectionPositionsAsync(int electionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            return election != null && election.StateElection == StateElection.Pending && election.ActiveState;
        }

        public async Task<bool> CanStartElectionAsync(int electionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            if (election == null || !election.ActiveState || election.StateElection != StateElection.Pending)
                return false;

            var activeElection = await GetActiveElectionAsync();
            if (activeElection != null && activeElection.Id != electionId)
                return false;

            
            var positions = await _electionPositionRepository.FindAsync(ep => ep.ElectionId == electionId);
            if (!positions.Any())
                return false;

           
            foreach (var position in positions)
            {
                var candidates = await _electionCandidateRepository.FindAsync(ec =>
                    ec.ElectionId == electionId &&
                    ec.ElectionPositionId == position.Id &&
                    ec.ActiveState);

                if (!candidates.Any())
                    return false;
            }

            return true;
        }

        public async Task<bool> CanCompleteElectionAsync(int electionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            return election != null && election.StateElection == StateElection.Inprogress && election.ActiveState;
        }

        public async Task<bool> CanCancelElectionAsync(int electionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            return election != null && (election.StateElection == StateElection.Pending ||
                                       election.StateElection == StateElection.Inprogress) &&
                                       election.ActiveState;
        }

        public async Task<(bool Success, string Message)> UpdateElectionAsync(Election election)
        {
            if (!await CanEditElectionAsync(election.Id))
                return (false, "Esta elección no puede ser editada en su estado actual");

            var success = await _repository.UpdateAsync(election);
            return success
                ? (true, "Elección actualizada exitosamente")
                : (false, "Error al actualizar la elección");
        }

        public async Task<(bool Success, string Message)> StartElectionAsync(int electionId, string comment)
        {
            if (!await CanStartElectionAsync(electionId))
                return (false, "Esta elección no puede ser iniciada en su estado actual");

            var election = await _repository.GetByIdAsync(electionId);
            election.StateElection = StateElection.Inprogress;

           
            var success = await _repository.UpdateAsync(election);
            return success
                ? (true, "Elección iniciada exitosamente")
                : (false, "Error al iniciar la elección");
        }

        public async Task<(bool Success, string Message)> CompleteElectionAsync(int electionId, string comment)
        {
            if (!await CanCompleteElectionAsync(electionId))
                return (false, "Esta elección no puede ser completada en su estado actual");

            var election = await _repository.GetByIdAsync(electionId);
            election.StateElection = StateElection.Completed;

            
            var success = await _repository.UpdateAsync(election);
            return success
                ? (true, "Elección completada exitosamente")
                : (false, "Error al completar la elección");
        }

        public async Task<(bool Success, string Message)> CancelElectionAsync(int electionId, string comment)
        {
            if (!await CanCancelElectionAsync(electionId))
                return (false, "Esta elección no puede ser cancelada en su estado actual");

            var election = await _repository.GetByIdAsync(electionId);
            election.StateElection = StateElection.Canceled;

            
            var success = await _repository.UpdateAsync(election);
            return success
                ? (true, "Elección cancelada exitosamente")
                : (false, "Error al cancelar la elección");
        }

        public async Task<IEnumerable<ElectionResult>> GetResultsForPositionAsync(int electionId, int positionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            if (election == null)
                return new List<ElectionResult>();

            var electionPosition = await _electionPositionRepository.FirstOrDefaultAsync(ep =>
                ep.ElectionId == electionId &&
                ep.PositionId == positionId);

            if (electionPosition == null)
                return new List<ElectionResult>();

            var position = await _electivePositionRepository.GetByIdAsync(positionId);
            if (position == null)
                return new List<ElectionResult>();

            var result = new ElectionResult
            {
                PositionId = position.Id,
                PositionName = position.Name,
                Results = new List<ElectionResult.CandidateResult>()
            };

            var votes = await _voteRepository.FindAsync(v =>
                v.ElectionId == electionId &&
                v.ElectionPositionId == electionPosition.Id);

            var totalVotes = votes.Count();

            var electionCandidates = await _electionCandidateRepository.FindAsync(ec =>
                ec.ElectionId == electionId &&
                ec.ElectionPositionId == electionPosition.Id);

            var candidateVotes = new Dictionary<int, int>();

            foreach (var vote in votes)
            {
                if (vote.ElectionCandidateId.HasValue)
                {
                    var candidateId = vote.ElectionCandidateId.Value;
                    if (!candidateVotes.ContainsKey(candidateId))
                        candidateVotes[candidateId] = 0;

                    candidateVotes[candidateId]++;
                }
            }

            var nullVotes = votes.Count(v => v.VoteNone);
            if (nullVotes > 0)
            {
                var percentage = totalVotes > 0 ? (double)nullVotes / totalVotes * 100 : 0;

                result.Results.Add(new ElectionResult.CandidateResult
                {
                    CandidateId = 0,
                    CandidateName = "Ninguno",
                    PartyNames = new List<string> { "N/A" },
                    PartyAcronyms = new List<string> { "N/A" },
                    VoteCount = nullVotes,
                    Percentage = Math.Round(percentage, 2)
                });
            }

            foreach (var electionCandidate in electionCandidates)
            {
                var candidateParty = await _candidatePartyRepository.GetByIdAsync(electionCandidate.CandidatePartyId);
                if (candidateParty == null) continue;

                var candidateId = electionCandidate.Id;
                var voteCount = candidateVotes.ContainsKey(candidateId) ? candidateVotes[candidateId] : 0;
                var percentage = totalVotes > 0 ? (double)voteCount / totalVotes * 100 : 0;

                var existingResult = result.Results.FirstOrDefault(r => r.CandidateId == candidateParty.CandidateId);

                if (existingResult != null)
                {
                    var party = await _politicalPartyRepository.GetByIdAsync(candidateParty.PartyId);
                    if (party != null)
                    {
                        existingResult.PartyNames.Add(party.Name);
                        existingResult.PartyAcronyms.Add(party.Acronym);
                    }
                }
                else
                { var party = await _politicalPartyRepository.GetByIdAsync(candidateParty.PartyId);

                    var partyNames = new List<string>();
                    var partyAcronyms = new List<string>();

                    if (party != null)
                    {
                        partyNames.Add(party.Name);
                        partyAcronyms.Add(party.Acronym);
                    }

                    result.Results.Add(new ElectionResult.CandidateResult
                    {
                        CandidateId = candidateParty.CandidateId,
                        CandidateName = $"{candidateParty.Candidate?.FirstName} {candidateParty.Candidate?.LastName}",
                        PartyNames = partyNames,
                        PartyAcronyms = partyAcronyms,
                        VoteCount = voteCount,
                        Percentage = Math.Round(percentage, 2)
                    });
                }
            }

             result.Results = result.Results
                .OrderByDescending(r => r.VoteCount)
                .ToList();

            return new List<ElectionResult> { result };
        }

        public async Task<List<int>> GetElectionYearsAsync()
        {
            var elections = await _repository.GetAllAsync();
            return elections
                .Select(e => e.Date.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();
        }

        public async Task<ElectionStatistics> GetElectionStatisticsAsync(int electionId)
        {
            var election = await _repository.GetByIdAsync(electionId);
            if (election == null)
                return new ElectionStatistics();
var positions = await _electionPositionRepository.FindAsync(p => p.ElectionId == electionId);
            
             var electionCandidates = await _electionCandidateRepository.FindAsync(ec => ec.ElectionId == electionId);
            var uniqueCandidateIds = new HashSet<int>();
            foreach (var ec in electionCandidates)
            {
                var candidateParty = await _candidatePartyRepository.GetByIdAsync(ec.CandidatePartyId);
                if (candidateParty != null)
                {
                    uniqueCandidateIds.Add(candidateParty.CandidateId);
                }
            }

            var participatingPartyIds = new HashSet<int>();
            foreach (var ec in electionCandidates)
            {
                var candidateParty = await _candidatePartyRepository.GetByIdAsync(ec.CandidatePartyId);
                if (candidateParty != null)
                {
                    participatingPartyIds.Add(candidateParty.PartyId);
                }
            }

            var votes = await _voteRepository.FindAsync(v => v.ElectionId == electionId);

            return new ElectionStatistics
            {
                TotalParties = participatingPartyIds.Count,
                TotalCandidates = uniqueCandidateIds.Count,
                TotalVotes = votes.Count(),
                TotalPositions = positions.Count()
            };
        }

        #endregion
    }
}