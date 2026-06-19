
using AutoMapper;
using eVote360.Application.Dtos.AllianceRequest;
using eVote360.Application.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eVote360.Application.Services
{
    public class AllianceRequestService : GenericService<AllianceRequest>, IAllianceRequestService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly IMapper _mapper;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;

        public AllianceRequestService(
            IGenericRepository<AllianceRequest> repository,
            IElectionRepository electionRepository,
            IPoliticalPartyRepository politicalPartyRepository,
            IMapper mapper)
            : base(repository)
        {
            _electionRepository = electionRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _mapper = mapper;
        }

        public async Task<AllianceRequestDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;
            
            var dto = _mapper.Map<AllianceRequestDto>(entity);
            
             if (string.IsNullOrEmpty(dto.RequestingPartyName) || string.IsNullOrEmpty(dto.RequestedPartyName))
            {
                var requestingParty = await _politicalPartyRepository.GetByIdAsync(entity.RequestingPartyId);
                var requestedParty = await _politicalPartyRepository.GetByIdAsync(entity.RequestedPartyId);
                
                if (requestingParty != null)
                {
                    dto.RequestingPartyName = requestingParty.Name;
                    dto.RequestingPartyAcronym = requestingParty.Acronym;
                }
                
                if (requestedParty != null)
                {
                    dto.RequestedPartyName = requestedParty.Name;
                    dto.RequestedPartyAcronym = requestedParty.Acronym;
                }
            }
            
            return dto;
        }

        public async Task<IEnumerable<AllianceRequestDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            return await MapEntityListToDtoListAsync(entities);
        }

        public async Task<IEnumerable<AllianceRequestDto>> GetPendingRequestsForPartyDtoAsync(int partyId)
        {
            var entities = await _repository.FindAsync(a =>
                a.RequestedPartyId == partyId &&
                a.StateAlliance == StateAlliance.Pending);
                
            return await MapEntityListToDtoListAsync(entities);
        }

        public async Task<IEnumerable<AllianceRequestDto>> GetRequestsSentByPartyDtoAsync(int partyId)
        {
            var entities = await _repository.FindAsync(a =>
                a.RequestingPartyId == partyId);
                
            return await MapEntityListToDtoListAsync(entities);
        }

        public async Task<IEnumerable<AllianceRequestDto>> GetActiveAlliancesForPartyDtoAsync(int partyId)
        {
            var entities = await _repository.FindAsync(a =>
                (a.RequestingPartyId == partyId || a.RequestedPartyId == partyId) &&
                a.StateAlliance == StateAlliance.Accepted);
                
            return await MapEntityListToDtoListAsync(entities);
        }

        public async Task<IEnumerable<AllianceRequestDto>> GetAlliancesByPartyDtoAsync(int partyId)
        {
            var entities = await _repository.FindAsync(a =>
                a.RequestingPartyId == partyId || a.RequestedPartyId == partyId);
                
            return await MapEntityListToDtoListAsync(entities);
        }

         public async Task<(bool Success, string Message)> CreateAllianceRequestAsync(CreateAllianceRequestDto createDto)
        {
            if (!await CanModifyAlliancesAsync())
                return (false, "No se pueden crear solicitudes de alianza mientras hay una elección activa");

            if (!await CanCreateAllianceRequestAsync(createDto.RequestingPartyId, createDto.RequestedPartyId))
                return (false, "Ya existe una solicitud de alianza pendiente o activa entre estos partidos");

            var alliance = _mapper.Map<AllianceRequest>(createDto);
            
            var createdAlliance = await _repository.AddAsync(alliance);
            if (createdAlliance == null)
                return (false, "Error al crear la solicitud de alianza");

            return (true, "Solicitud de alianza creada exitosamente");
        }

        public async Task<(bool Success, string Message)> RespondAllianceRequestAsync(int id, RespondAllianceRequestDto respondDto)
        {
            if (!await CanModifyAlliancesAsync())
                return (false, "No se pueden responder solicitudes de alianza mientras hay una elección activa");

            var alliance = await _repository.GetByIdAsync(id);
            if (alliance == null)
                return (false, "La solicitud de alianza no existe");

            if (alliance.StateAlliance != StateAlliance.Pending)
                return (false, "Esta solicitud ya ha sido respondida");

            alliance.StateAlliance = respondDto.Response;
            alliance.ResponseDate = DateTime.Now;
            alliance.Comments = (alliance.Comments ?? "") + (string.IsNullOrEmpty(respondDto.Comments) ? "" : "\nRespuesta: " + respondDto.Comments);

            var updated = await _repository.UpdateAsync(alliance);
            if (!updated)
                return (false, "Error al responder a la solicitud de alianza");

            string action = respondDto.Response == StateAlliance.Accepted ? "aceptada" : "rechazada";
            return (true, $"Solicitud de alianza {action} exitosamente");
        }

        public async Task<bool> CanModifyAlliancesAsync()
        {
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Inprogress);

            return activeElection == null;
        }

        public async Task<bool> CanCreateAllianceRequestAsync(int requestingPartyId, int requestedPartyId)
        {
            var existingAlliance = await _repository.FirstOrDefaultAsync(a =>
                ((a.RequestingPartyId == requestingPartyId && a.RequestedPartyId == requestedPartyId) ||
                 (a.RequestingPartyId == requestedPartyId && a.RequestedPartyId == requestingPartyId)) &&
                (a.StateAlliance == StateAlliance.Pending || a.StateAlliance == StateAlliance.Accepted));

            return existingAlliance == null;
        }
        
        public async Task<(bool Success, string Message)> CancelAllianceRequestAsync(int id)
        {
            if (!await CanModifyAlliancesAsync())
                return (false, "No se pueden cancelar solicitudes de alianza mientras hay una elección activa");

            var alliance = await _repository.GetByIdAsync(id);
            if (alliance == null)
                return (false, "La solicitud de alianza no existe");

            if (alliance.StateAlliance != StateAlliance.Pending)
                return (false, "Solo se pueden cancelar solicitudes pendientes");

            var deleted = await _repository.DeleteAsync(id);
            if (!deleted)
                return (false, "Error al cancelar la solicitud de alianza");

            return (true, "Solicitud de alianza cancelada exitosamente");
        }

        private async Task<IEnumerable<AllianceRequestDto>> MapEntityListToDtoListAsync(IEnumerable<AllianceRequest> entities)
        {
            var dtos = _mapper.Map<IEnumerable<AllianceRequestDto>>(entities).ToList();
            
            var partyIds = new HashSet<int>();
            foreach (var entity in entities)
            {
                partyIds.Add(entity.RequestingPartyId);
                partyIds.Add(entity.RequestedPartyId);
            }
            
            var parties = new Dictionary<int, PoliticalParty>();
            foreach (int partyId in partyIds)
            {
                var party = await _politicalPartyRepository.GetByIdAsync(partyId);
                if (party != null)
                {
                    parties[partyId] = party;
                }
            }
            
            foreach (var dto in dtos)
            {
                if (string.IsNullOrEmpty(dto.RequestingPartyName) && parties.TryGetValue(dto.RequestingPartyId, out var requestingParty))
                {
                    dto.RequestingPartyName = requestingParty.Name;
                    dto.RequestingPartyAcronym = requestingParty.Acronym;
                }
                
                if (string.IsNullOrEmpty(dto.RequestedPartyName) && parties.TryGetValue(dto.RequestedPartyId, out var requestedParty))
                {
                    dto.RequestedPartyName = requestedParty.Name;
                    dto.RequestedPartyAcronym = requestedParty.Acronym;
                }
            }
            
            return dtos;
        }

         [Obsolete("Usar GetPendingRequestsForPartyDtoAsync en su lugar")]
        public async Task<IEnumerable<AllianceRequest>> GetPendingRequestsForPartyAsync(int partyId)
        {
            return await _repository.FindAsync(a =>
                a.RequestedPartyId == partyId &&
                a.StateAlliance == StateAlliance.Pending);
        }

        [Obsolete("Usar GetRequestsSentByPartyDtoAsync en su lugar")]
        public async Task<IEnumerable<AllianceRequest>> GetRequestsSentByPartyAsync(int partyId)
        {
            return await _repository.FindAsync(a =>
                a.RequestingPartyId == partyId);
        }

        [Obsolete("Usar GetActiveAlliancesForPartyDtoAsync en su lugar")]
        public async Task<IEnumerable<AllianceRequest>> GetActiveAlliancesForPartyAsync(int partyId)
        {
            return await _repository.FindAsync(a =>
                (a.RequestingPartyId == partyId || a.RequestedPartyId == partyId) &&
                a.StateAlliance == StateAlliance.Accepted);
        }

        [Obsolete("Usar CreateAllianceRequestAsync(CreateAllianceRequestDto) en su lugar")]
        public async Task<AllianceRequest> CreateAllianceRequestAsync(int requestingPartyId, int requestedPartyId)
        {
            if (!await CanCreateAllianceRequestAsync(requestingPartyId, requestedPartyId))
                return null;

            var alliance = new AllianceRequest
            {
                Id = 0,
                RequestingPartyId = requestingPartyId,
                RequestedPartyId = requestedPartyId,
                RequestDate = DateTime.Now,
                StateAlliance = StateAlliance.Pending,
                ActiveState = true
            };

            return await _repository.AddAsync(alliance);
        }

        [Obsolete("Usar RespondAllianceRequestAsync(int, RespondAllianceRequestDto) en su lugar")]
        public async Task<bool> RespondToAllianceRequestAsync(int allianceRequestId, bool accept)
        {
            var alliance = await _repository.GetByIdAsync(allianceRequestId);
            if (alliance == null || alliance.StateAlliance != StateAlliance.Pending)
                return false;

            alliance.StateAlliance = accept ? StateAlliance.Accepted : StateAlliance.Rejected;
            alliance.ResponseDate = DateTime.Now;

            return await _repository.UpdateAsync(alliance);
        }

        [Obsolete("Usar GetAlliancesByPartyDtoAsync en su lugar")]
        public async Task<IEnumerable<AllianceRequest>> GetAlliancesByPartyAsync(int partyId)
        {
            return await _repository.FindAsync(a =>
                a.RequestingPartyId == partyId || a.RequestedPartyId == partyId);
        }

        [Obsolete("Usar CreateAllianceRequestAsync(CreateAllianceRequestDto) en su lugar")]
        public async Task<(bool Success, string Message)> CreateAllianceRequestAsync(AllianceRequest alliance)
        {
            if (!await CanModifyAlliancesAsync())
                return (false, "No se pueden crear solicitudes de alianza mientras hay una elección activa");

            if (!await CanCreateAllianceRequestAsync(alliance.RequestingPartyId, alliance.RequestedPartyId))
                return (false, "Ya existe una solicitud de alianza pendiente o activa entre estos partidos");

            var createdAlliance = await _repository.AddAsync(alliance);
            if (createdAlliance == null)
                return (false, "Error al crear la solicitud de alianza");

            return (true, "Solicitud de alianza creada exitosamente");
        }

        [Obsolete("Usar RespondAllianceRequestAsync(int, RespondAllianceRequestDto) en su lugar")]
        public async Task<(bool Success, string Message)> RespondAllianceRequestAsync(int id, StateAlliance response, string comments)
        {
            
            var respondDto = new RespondAllianceRequestDto
            {
                Id = id,
                Response = response,
                Comments = comments
            };
            
            return await RespondAllianceRequestAsync(id, respondDto);
        }

        public async Task<IEnumerable<AllianceRequestDto>> GetApprovedAlliancesByPartyDtosAsync(int partyId)
        {
            
            var alliances = await GetActiveAlliancesForPartyAsync(partyId);

            
            var dtos = _mapper.Map<IEnumerable<AllianceRequestDto>>(alliances);

            return dtos;
        }

        public async Task<IEnumerable<AllianceRequestDto>> GetPendingRequestsForPartyDtosAsync(int partyId)
        {
            
            var pendingRequests = await GetPendingRequestsForPartyAsync(partyId);

           
            var dtos = _mapper.Map<IEnumerable<AllianceRequestDto>>(pendingRequests);

            return dtos;
        }
    }
}
