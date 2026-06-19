using AutoMapper;
using eVote360.Application.Dtos.Vote;
using eVote360.Application.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using static eVote360.Application.Interfaces.IVoteService;

namespace eVote360.Application.Services
{
    public class VoteService : GenericService<Vote>, IVoteService
    {
        private readonly ICitizenRepository _citizenRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly IElectionPositionRepository _electionPositionRepository;
        private readonly IElectionCandidateRepository _electionCandidateRepository;
        private readonly ICandidateRepository _candidateRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly ICandidatePartyRepository _candidatePartyRepository;
        private readonly IElectivePositionRepository _electivePositionRepository;
        private readonly IElectionPositionService _electionPositionService;
        private readonly IMapper _mapper;

        public VoteService(
            IGenericRepository<Vote> repository,
            ICitizenRepository citizenRepository,
            IElectionRepository electionRepository,
            IElectionPositionRepository electionPositionRepository,
            IElectionCandidateRepository electionCandidateRepository,
            ICandidateRepository candidateRepository,
            IPoliticalPartyRepository politicalPartyRepository,
            ICandidatePartyRepository candidatePartyRepository,
            IElectivePositionRepository electivePositionRepository,
            IElectionPositionService electionPositionService,
            IMapper mapper)
            : base(repository)
        {
            _citizenRepository = citizenRepository;
            _electionRepository = electionRepository;
            _electionPositionRepository = electionPositionRepository;
            _electionCandidateRepository = electionCandidateRepository;
            _candidateRepository = candidateRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _candidatePartyRepository = candidatePartyRepository;
            _electivePositionRepository = electivePositionRepository;
            _electionPositionService = electionPositionService;
            _mapper = mapper;
        }

        #region DTO Methods

        public async Task<VoteDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;
            
            return _mapper.Map<VoteDto>(entity);
        }

        public async Task<IEnumerable<VoteDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<VoteDto>>(entities);
        }

        public async Task<(bool Success, string Message)> RegisterVoteDtoAsync(CreateVoteDto createDto)
        {
            if (createDto == null)
                return (false, "El DTO de creación no puede ser nulo");

            
            var vote = _mapper.Map<Vote>(createDto);
            vote.VoteDate = DateTime.Now;

            return await RegisterVoteAsync(vote);
        }

        public async Task<IEnumerable<AvailablePositionDto>> GetAvailablePositionsForVotingDtoAsync(int citizenId)
        {
           
            var positions = await GetAvailablePositionsForVotingAsync(citizenId);
            var result = new List<AvailablePositionDto>();

            foreach (var position in positions)
            {
                var electivePosition = await _electivePositionRepository.GetByIdAsync(position.PositionId);
                var totalCandidates = await _electionPositionService.GetTotalCandidatesForPositionAsync(position.Id);

                result.Add(new AvailablePositionDto
                {
                    Id = position.Id,
                    PositionId = position.PositionId,
                    Name = electivePosition?.Name ?? "Puesto sin nombre",
                    Description = electivePosition?.Description,
                    TotalCandidates = totalCandidates
                });
            }

            return result;
        }

        public async Task<IEnumerable<VotingCandidateDto>> GetCandidatesForPositionDtoAsync(int positionId)
        {
           
            var candidates = await GetCandidatesForPositionAsync(positionId);
            
           
            return _mapper.Map<IEnumerable<VotingCandidateDto>>(candidates);
        }

        public async Task<VoteSummaryDto> GetVoteSummaryForCitizenDtoAsync(int citizenId, int electionId)
        {
            var votes = await GetVotesForCitizenInElectionAsync(citizenId, electionId);
            var election = await _electionRepository.GetByIdAsync(electionId);
            var citizen = await _citizenRepository.GetByIdAsync(citizenId);

            var summary = new VoteSummaryDto
            {
                CitizenId = citizenId,
                CitizenName = citizen != null ? $"{citizen.FirstName} {citizen.LastName}" : "Ciudadano",
                ElectionId = electionId,
                ElectionName = election?.Name ?? "Elección",
                VoteItems = new List<VoteSummaryItemDto>()
            };

            foreach (var vote in votes)
            {
                var electionPosition = await _electionPositionRepository.GetByIdAsync(vote.ElectionPositionId);
                var position = await _electivePositionRepository.GetByIdAsync(electionPosition.PositionId);
                
                string candidateInfo = "Voto en blanco";
                
                if (!vote.VoteNone && vote.ElectionCandidateId.HasValue)
                {
                    var candidates = await GetCandidatesForPositionAsync(vote.ElectionPositionId);
                    var candidate = candidates.FirstOrDefault(c => c.ElectionCandidateId == vote.ElectionCandidateId);
                    
                    if (candidate != null)
                    {
                        candidateInfo = $"{candidate.CandidateName} - {candidate.PartyName} ({candidate.PartyAcronym})";
                    }
                }
                
                summary.VoteItems.Add(new VoteSummaryItemDto
                {
                    PositionId = position?.Id ?? 0,
                    PositionName = position?.Name ?? "Posición desconocida",
                    CandidateInfo = candidateInfo,
                    VoteDate = vote.VoteDate
                });
            }

            return summary;
        }

        #endregion

        #region Original Methods

        public async Task<(bool CanVote, string Message)> CanCitizenVoteAsync(int citizenId, int electionId)
        {
            var citizen = await _citizenRepository.GetByIdAsync(citizenId);
            if (citizen == null)
                return (false, "Ciudadano no encontrado");

            if (!citizen.ActiveState)
                return (false, "El ciudadano está inactivo y no puede votar");

            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
                return (false, "Elección no encontrada");

            if (election.StateElection != StateElection.Inprogress)
                return (false, "No hay ningún proceso electoral en estos momentos");

            return (true, "El ciudadano puede votar");
        }

        public async Task<bool> HasCitizenVotedForPositionAsync(int citizenId, int electionId, int positionId)
        {
            var existingVote = await _repository.FirstOrDefaultAsync(v =>
                v.CitizenId == citizenId &&
                v.ElectionId == electionId &&
                v.ElectionPositionId == positionId);

            return existingVote != null;
        }

        public async Task<(bool Success, string Message)> RegisterVoteAsync(Vote vote)
        {
            var (canVote, message) = await CanCitizenVoteAsync(vote.CitizenId, vote.ElectionId);
            if (!canVote)
                return (false, message);

            if (await HasCitizenVotedForPositionAsync(vote.CitizenId, vote.ElectionId, vote.ElectionPositionId))
                return (false, "El ciudadano ya ha votado por este puesto en esta elección");

            vote.VoteDate = DateTime.Now;

            if (vote.VoteNone && vote.ElectionCandidateId.HasValue)
                return (false, "No puede seleccionar un candidato y votar nulo al mismo tiempo");

            if (!vote.VoteNone && !vote.ElectionCandidateId.HasValue)
                return (false, "Debe seleccionar un candidato o votar nulo");

            var registeredVote = await _repository.AddAsync(vote);
            if (registeredVote == null)
                return (false, "Error al registrar el voto");

            return (true, "Voto registrado exitosamente");
        }

        public async Task<IEnumerable<ElectionPosition>> GetAvailablePositionsForVotingAsync(int citizenId)
        {
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e => e.StateElection == StateElection.Inprogress);
            if (activeElection == null)
                return new List<ElectionPosition>();

            var allPositions = await _electionPositionRepository.FindAsync(ep => ep.ElectionId == activeElection.Id);

            var result = new List<ElectionPosition>();
            foreach (var position in allPositions)
            {
                var hasVoted = await HasCitizenVotedForPositionAsync(citizenId, activeElection.Id, position.Id);
                if (!hasVoted)
                {
                    result.Add(position);
                }
            }

            return result;
        }

        public async Task<IEnumerable<ElectionCandidateWithParty>> GetCandidatesForPositionAsync(int positionId)
        {
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e => e.StateElection == StateElection.Inprogress);
            if (activeElection == null)
                return new List<ElectionCandidateWithParty>();

            var electionCandidates = await _electionCandidateRepository.FindAsync(ec =>
                ec.ElectionId == activeElection.Id &&
                ec.ElectionPositionId == positionId &&
                ec.ActiveState);

            var result = new List<ElectionCandidateWithParty>();

            foreach (var electionCandidate in electionCandidates)
            {
                var candidateParty = await _candidatePartyRepository.GetByIdAsync(electionCandidate.CandidatePartyId);
                if (candidateParty == null) continue;

                var candidate = await _candidateRepository.GetByIdAsync(candidateParty.CandidateId);
                if (candidate == null || !candidate.ActiveState) continue;

                var party = await _politicalPartyRepository.GetByIdAsync(candidateParty.PartyId);
                if (party == null || !party.ActiveState) continue;

                result.Add(new ElectionCandidateWithParty
                {
                    ElectionCandidateId = electionCandidate.Id,
                    CandidateId = candidate.Id,
                    CandidateName = $"{candidate.FirstName} {candidate.LastName}",
                    CandidatePhoto = (candidate.PhotoUrl ?? "").TrimStart('/'),   
                    PartyId = party.Id,
                    PartyName = party.Name,
                    PartyAcronym = party.Acronym,
                    PartyLogo = (party.LogoUrl ?? "").TrimStart('/')            
                });
            }

            return result;
        }

        public async Task<VotingStatistics> GetVotingStatisticsAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
                return new VotingStatistics();

            var allCitizens = await _citizenRepository.FindAsync(c => c.ActiveState);
            var totalVoters = allCitizens.Count();

            var allVotes = await _repository.FindAsync(v => v.ElectionId == electionId);
            var totalVotesCast = allVotes.Count();

            var participationPercentage = totalVoters > 0
                ? Math.Round((double)totalVotesCast / totalVoters * 100, 2)
                : 0;

            var electionPositions = await _electionPositionRepository.FindAsync(ep => ep.ElectionId == electionId);

            var votesByPosition = new Dictionary<string, int>();
            foreach (var position in electionPositions)
            {
                var electivePosition = await _electivePositionRepository.GetByIdAsync(position.PositionId);
                if (electivePosition != null)
                {
                    var positionVotes = allVotes.Count(v => v.ElectionPositionId == position.Id);
                    votesByPosition[electivePosition.Name] = positionVotes;
                }
            }

            return new VotingStatistics
            {
                TotalVoters = totalVoters,
                TotalVotesCast = totalVotesCast,
                ParticipationPercentage = participationPercentage,
                VotesByPosition = votesByPosition
            };
        }

        public async Task<int> GetTotalVotesForElectionAsync(int electionId)
        {
            var votes = await _repository.FindAsync(v => v.ElectionId == electionId);
            return votes.Count();
        }

        public async Task<int> GetTotalVotersForElectionAsync(int electionId)
        {
            var votes = await _repository.FindAsync(v => v.ElectionId == electionId);
            return votes.Select(v => v.CitizenId).Distinct().Count();
        }

        public async Task<IEnumerable<Vote>> GetVotesForCitizenInElectionAsync(int citizenId, int electionId)
        {
            return await _repository.FindAsync(v => v.CitizenId == citizenId && v.ElectionId == electionId);
        }

        #endregion
    }
}
