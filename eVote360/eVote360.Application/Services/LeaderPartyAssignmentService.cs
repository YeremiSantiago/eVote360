using AutoMapper;
using eVote360.Application.Dtos.LeaderPartyAssignment;
using eVote360.Application.Interfaces;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static eVote360.Application.Interfaces.ILeaderPartyAssignmentService;

namespace eVote360.Application.Services
{
   public class LeaderPartyAssignmentService : GenericService<LeaderPartyAssignment>, ILeaderPartyAssignmentService
   {
        private readonly IUserRepository _userRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly IMapper _mapper;

        public LeaderPartyAssignmentService(
            IGenericRepository<LeaderPartyAssignment> repository,
            IUserRepository userRepository,
            IPoliticalPartyRepository politicalPartyRepository,
            IElectionRepository electionRepository,
            IMapper mapper)
            : base(repository)
        {
            _userRepository = userRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _electionRepository = electionRepository;
            _mapper = mapper;
        }

        #region DTO Methods

        public async Task<LeaderPartyAssignmentDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdWithIncludesAsync(
                id,
                a => a.User,
                a => a.PoliticalParty);
            
            if (entity == null)
                return null;

            var dto = new LeaderPartyAssignmentDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                UserFullName = $"{entity.User?.FirstName} {entity.User?.LastName}",
                PartyId = entity.PartyId,
                PartyName = entity.PoliticalParty?.Name,
                PartyAcronym = entity.PoliticalParty?.Acronym,
                AssignmentDate = entity.AssignmentDate,
                ActiveState = entity.ActiveState
            };

            return dto;
        }

        public async Task<IEnumerable<LeaderPartyAssignmentDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllWithIncludesAsync(
                a => a.User,
                a => a.PoliticalParty);

            var dtos = entities.Select(entity => new LeaderPartyAssignmentDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                UserFullName = $"{entity.User?.FirstName} {entity.User?.LastName}",
                PartyId = entity.PartyId,
                PartyName = entity.PoliticalParty?.Name,
                PartyAcronym = entity.PoliticalParty?.Acronym,
                AssignmentDate = entity.AssignmentDate,
                ActiveState = entity.ActiveState
            }).ToList();

            return dtos;
        }

        public async Task<IEnumerable<LeaderPartyAssignmentDto>> GetLeaderAssignmentsDtosAsync()
        {
            var assignmentInfos = await GetLeaderAssignmentsInfoAsync();
            
            var dtos = assignmentInfos.Select(info => new LeaderPartyAssignmentDto
            {
                Id = info.AssignmentId,
                UserId = info.UserId,
                UserFullName = info.UserFullName,
                PartyId = info.PartyId,
                PartyName = info.PartyName,
                PartyAcronym = info.PartyAcronym,
                AssignmentDate = info.AssignmentDate,
                ActiveState = true 
            }).ToList();
            
            return dtos;
        }

        public async Task<(bool Success, string Message, LeaderPartyAssignmentDto Assignment)> CreateAssignmentDtoAsync(CreateLeaderPartyAssignmentDto createDto)
        {
            if (createDto == null)
                return (false, "El DTO de creación no puede ser nulo", null);

           
            var (success, message, assignment) = await CreateAssignmentAsync(createDto.UserId, createDto.PartyId);

            
            if (success && assignment != null)
            {
              
                var completeAssignment = await _repository.GetByIdWithIncludesAsync(
                    assignment.Id,
                    a => a.User,
                    a => a.PoliticalParty);

                if (completeAssignment != null)
                {
                    var dto = new LeaderPartyAssignmentDto
                    {
                        Id = completeAssignment.Id,
                        UserId = completeAssignment.UserId,
                        UserFullName = $"{completeAssignment.User?.FirstName} {completeAssignment.User?.LastName}",
                        PartyId = completeAssignment.PartyId,
                        PartyName = completeAssignment.PoliticalParty?.Name,
                        PartyAcronym = completeAssignment.PoliticalParty?.Acronym,
                        AssignmentDate = completeAssignment.AssignmentDate,
                        ActiveState = completeAssignment.ActiveState
                    };

                    return (true, message, dto);
                }
            }

            return (success, message, null);
        }

        #endregion

        #region Original Methods

        public async Task<IEnumerable<LeaderPartyAssignment>> GetActiveAssignmentsAsync()
        {
            return await _repository.FindAsync(a => a.ActiveState);
        }

        public async Task<LeaderPartyAssignment> GetAssignmentByUserAndPartyAsync(int userId, int partyId)
        {
            return await _repository.FirstOrDefaultAsync(a =>
                a.UserId == userId &&
                a.PartyId == partyId &&
                a.ActiveState);
        }

        public async Task<bool> IsUserAssignedToAnyPartyAsync(int userId)
        {
            var assignment = await _repository.FirstOrDefaultAsync(a =>
                a.UserId == userId &&
                a.ActiveState);

            return assignment != null;
        }

        public async Task<bool> CanModifyAssignmentsAsync()
        {
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Inprogress);

            return activeElection == null;
        }

        public async Task<(bool Success, string Message, LeaderPartyAssignment Assignment)> CreateAssignmentAsync(int userId, int partyId)
        {
            if (!await CanModifyAssignmentsAsync())
                return (false, "No se pueden crear asignaciones mientras hay una elección activa", null);

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return (false, "El usuario no existe", null);

            if (!user.ActiveState)
                return (false, "El usuario está inactivo", null);

            if (user.Role != Role.PoliticalLeader)
                return (false, "El usuario no tiene el rol de dirigente político", null);

            var party = await _politicalPartyRepository.GetByIdAsync(partyId);
            if (party == null)
                return (false, "El partido político no existe", null);

            if (!party.ActiveState)
                return (false, "El partido político está inactivo", null);

            if (await IsUserAssignedToAnyPartyAsync(userId))
                return (false, "Este dirigente ya está relacionado con otro partido político", null);

            var assignment = new LeaderPartyAssignment
            {
                Id = 0, 
                UserId = userId,
                PartyId = partyId,
                AssignmentDate = DateTime.Now,
                ActiveState = true
            };

            var createdAssignment = await _repository.AddAsync(assignment);
            if (createdAssignment == null)
                return (false, "Error al crear la asignación", null);

            return (true, "Asignación creada exitosamente", createdAssignment);
        }

        public async Task<(bool Success, string Message)> RemoveAssignmentAsync(int assignmentId)
        {
            if (!await CanModifyAssignmentsAsync())
                return (false, "No se pueden eliminar asignaciones mientras hay una elección activa");

            var assignment = await _repository.GetByIdAsync(assignmentId);
            if (assignment == null)
                return (false, "La asignación no existe");

            var result = await _repository.DeleteAsync(assignmentId);
            if (!result)
                return (false, "Error al eliminar la asignación");

            return (true, "Asignación eliminada exitosamente");
        }

        public async Task<IEnumerable<LeaderAssignmentInfo>> GetLeaderAssignmentsInfoAsync()
        {
            var assignments = await _repository.GetAllWithIncludesAsync(
                a => a.User,
                a => a.PoliticalParty);

            var result = assignments
                .Where(a => a.ActiveState)
                .Select(a => new LeaderAssignmentInfo
                {
                    AssignmentId = a.Id,
                    UserId = a.UserId,
                    UserFullName = $"{a.User?.FirstName} {a.User?.LastName}",
                    PartyId = a.PartyId,
                    PartyName = a.PoliticalParty?.Name,
                    PartyAcronym = a.PoliticalParty?.Acronym,
                    AssignmentDate = a.AssignmentDate
                })
                .ToList();

            return result;
        }

        public async Task<bool> HasLeaderPartyAssignmentAsync(int userId)
        {
            var assignment = await _repository.FirstOrDefaultAsync(a => a.UserId == userId && a.ActiveState);
            return assignment != null;
        }

        public override async Task<LeaderPartyAssignment> AddAsync(LeaderPartyAssignment assignment)
        {
            throw new InvalidOperationException("Use CreateAssignmentAsync para crear asignaciones de dirigentes");
        }

        public override async Task<bool> UpdateAsync(LeaderPartyAssignment assignment)
        {
            if (!await CanModifyAssignmentsAsync())
                return false;

            return await base.UpdateAsync(assignment);
        }

        public override async Task<bool> SetActiveStateAsync(int id, bool activeState)
        {
            if (!await CanModifyAssignmentsAsync())
                return false;

            return await base.SetActiveStateAsync(id, activeState);
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            if (!await CanModifyAssignmentsAsync())
                return false;

            return await base.DeleteAsync(id);
        }

        #endregion
    }
}
