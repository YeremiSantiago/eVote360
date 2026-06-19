using AutoMapper;
using eVote360.Application.Dtos.PoliticalParty;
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
    public class PoliticalPartyService : GenericService<PoliticalParty>, IPoliticalPartyService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly ICandidatePartyRepository _candidatePartyRepository;
        private readonly IMapper _mapper;

        public PoliticalPartyService(
            IGenericRepository<PoliticalParty> repository,
            IElectionRepository electionRepository,
            ICandidatePartyRepository candidatePartyRepository,
            IMapper mapper)
            : base(repository)
        {
            _electionRepository = electionRepository;
            _candidatePartyRepository = candidatePartyRepository;
            _mapper = mapper;
        }

        
        public async Task<PoliticalPartyDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;

            var dto = _mapper.Map<PoliticalPartyDto>(entity);
           
            var assignments = await _candidatePartyRepository.FindAsync(cp => cp.PartyId == id);
            dto.CandidatesCount = assignments.Count();
            
            return dto;
        }

        public async Task<IEnumerable<PoliticalPartyDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<PoliticalPartyDto>>(entities).ToList();

           
            foreach (var dto in dtos)
            {
                var assignments = await _candidatePartyRepository.FindAsync(cp => cp.PartyId == dto.Id);
                dto.CandidatesCount = assignments.Count();
            }

            return dtos;
        }

        public async Task<(bool Success, string Message, PoliticalPartyDto Party)> CreatePartyDtoAsync(CreatePoliticalPartyDto createDto, string logoUrl)
        {
            if (createDto == null)
                return (false, "El DTO de creación no puede ser nulo", null);

            
            if (!await CanModifyPartiesAsync())
                return (false, "No se pueden crear partidos políticos mientras hay una elección activa", null);

             if (await AcronymExistsAsync(createDto.Acronym))
                return (false, $"Ya existe un partido con las siglas '{createDto.Acronym}'", null);

            var party = _mapper.Map<PoliticalParty>(createDto);
            party.LogoUrl = logoUrl;
            party.ActiveState = true;

            var createdParty = await _repository.AddAsync(party);
            if (createdParty == null)
                return (false, "Error al crear el partido político", null);

            
            var partyDto = _mapper.Map<PoliticalPartyDto>(createdParty);
            partyDto.CandidatesCount = 0; 

            return (true, "Partido político creado exitosamente", partyDto);
        }

        public async Task<(bool Success, string Message)> UpdatePartyDtoAsync(UpdatePoliticalPartyDto updateDto, string logoUrl)
        {
            if (updateDto == null)
                return (false, "El DTO de actualización no puede ser nulo");

            
            if (!await CanModifyPartiesAsync())
                return (false, "No se pueden editar partidos políticos mientras hay una elección activa");

           
            if (await AcronymExistsAsync(updateDto.Acronym, updateDto.Id))
                return (false, $"Ya existe otro partido con las siglas '{updateDto.Acronym}'");

            
            var existingParty = await _repository.GetByIdAsync(updateDto.Id);
            if (existingParty == null)
                return (false, "El partido político no existe");

            
            existingParty.Name = updateDto.Name;
            existingParty.Acronym = updateDto.Acronym;
            existingParty.Description = updateDto.Description; 
            existingParty.ActiveState = updateDto.ActiveState;

            
            if (updateDto.ChangeLogo)
            {
                existingParty.LogoUrl = logoUrl;
            }

            
            var updated = await _repository.UpdateAsync(existingParty);
            if (!updated)
                return (false, "Error al actualizar el partido político");

            return (true, "Partido político actualizado exitosamente");
        }

        public async Task<IEnumerable<PoliticalPartyDto>> GetActivePartiesDtosAsync()
        {
            var entities = await GetActivePartiesAsync();
            var dtos = _mapper.Map<IEnumerable<PoliticalPartyDto>>(entities).ToList();

            
            foreach (var dto in dtos)
            {
                var assignments = await _candidatePartyRepository.FindAsync(cp => cp.PartyId == dto.Id);
                dto.CandidatesCount = assignments.Count();
            }

            return dtos;
        }

        public async Task<IEnumerable<PoliticalPartyDto>> FindPartiesByNameOrAcronymDtosAsync(string searchTerm)
        {
            var entities = await FindPartiesByNameOrAcronymAsync(searchTerm);
            var dtos = _mapper.Map<IEnumerable<PoliticalPartyDto>>(entities).ToList();

            
            foreach (var dto in dtos)
            {
                var assignments = await _candidatePartyRepository.FindAsync(cp => cp.PartyId == dto.Id);
                dto.CandidatesCount = assignments.Count();
            }

            return dtos;
        }

        public async Task<(bool Success, string Message)> SetPartyStatusAsync(int id, bool activeState)
        {
            if (!await CanModifyPartiesAsync())
                return (false, "No se pueden modificar partidos políticos mientras hay una elección activa");

            var party = await _repository.GetByIdAsync(id);
            if (party == null)
                return (false, "El partido político no existe");

            
            if (!activeState)
            {
                var partyCandidates = await _candidatePartyRepository.FindAsync(cp =>
                    cp.PartyId == id && cp.ActiveState);

                foreach (var cp in partyCandidates)
                {
                    cp.ActiveState = false;
                    await _candidatePartyRepository.UpdateAsync(cp);
                }
            }

            party.ActiveState = activeState;
            var updated = await _repository.UpdateAsync(party);

            if (!updated)
                return (false, "Error al actualizar el estado del partido político");

            string action = activeState ? "activado" : "desactivado";
            return (true, $"Partido político {action} exitosamente");
        }

        
        public async Task<IEnumerable<PoliticalParty>> GetActivePartiesAsync()
        {
            return await _repository.FindAsync(p => p.ActiveState);
        }

        public async Task<IEnumerable<PoliticalParty>> FindPartiesByNameOrAcronymAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetActivePartiesAsync();

            searchTerm = searchTerm.ToLower().Trim();

            return await _repository.FindAsync(p =>
                (p.Name.ToLower().Contains(searchTerm) ||
                 p.Acronym.ToLower().Contains(searchTerm)) &&
                p.ActiveState);
        }

        public async Task<bool> AcronymExistsAsync(string acronym, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(acronym))
                return false;

            var existingParty = await _repository.FirstOrDefaultAsync(p =>
                p.Acronym.ToLower() == acronym.ToLower() &&
                (excludeId == null || p.Id != excludeId));

            return existingParty != null;
        }

        public async Task<bool> CanModifyPartiesAsync()
        {
            var activeElection = await _electionRepository.FindAsync(e => e.StateElection == StateElection.Inprogress);
            return !activeElection.Any();
        }

        
        public override async Task<PoliticalParty> AddAsync(PoliticalParty party)
        {
            if (!await CanModifyPartiesAsync())
                return null;

            if (await AcronymExistsAsync(party.Acronym))
                return null;

            party.ActiveState = true;

            return await base.AddAsync(party);
        }

        public override async Task<bool> UpdateAsync(PoliticalParty party)
        {
            if (!await CanModifyPartiesAsync())
                return false;

            if (await AcronymExistsAsync(party.Acronym, party.Id))
                return false;

            return await base.UpdateAsync(party);
        }

        public override async Task<bool> SetActiveStateAsync(int id, bool activeState)
        {
            var (Success, _) = await SetPartyStatusAsync(id, activeState);
            return Success;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            if (!await CanModifyPartiesAsync())
                return false;

            return await base.DeleteAsync(id);
        }
    }
}
