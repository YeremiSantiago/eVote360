using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Services
{
    public class ElectionPositionService : GenericService<ElectionPosition>, IElectionPositionService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly IElectivePositionRepository _electivePositionRepository;
        private readonly IElectionCandidateRepository _electionCandidateRepository;

        public ElectionPositionService(
            IGenericRepository<ElectionPosition> repository,
            IElectionRepository electionRepository,
            IElectivePositionRepository electivePositionRepository,
            IElectionCandidateRepository electionCandidateRepository)
            : base(repository)
        {
            _electionRepository = electionRepository;
            _electivePositionRepository = electivePositionRepository;
            _electionCandidateRepository = electionCandidateRepository;
        }

        public async Task<IEnumerable<ElectionPosition>> GetPositionsByElectionAsync(int electionId)
        {
            return await _repository.FindAsync(ep => ep.ElectionId == electionId);
        }

        public async Task<int> GetTotalCandidatesForPositionAsync(int electionPositionId)
        {
            var candidates = await _electionCandidateRepository.FindAsync(ec =>
                ec.ElectionPositionId == electionPositionId &&
                ec.ActiveState);

            return candidates.Count();
        }

        public async Task<(bool Success, string Message)> AddPositionToElectionAsync(int electionId, int positionId)
        {
            
            bool alreadyAssigned = await _repository.ExistsAsync(ep =>
                ep.ElectionId == electionId &&
                ep.PositionId == positionId);

            if (alreadyAssigned)
                return (false, "Este puesto ya está asignado a esta elección");

           
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
                return (false, "La elección no existe");

            
            var position = await _electivePositionRepository.GetByIdAsync(positionId);
            if (position == null)
                return (false, "El puesto electivo no existe");

            if (!position.ActiveState)
                return (false, "El puesto electivo está inactivo");

            
            var electionPosition = new ElectionPosition
            {
                Id = 0,
                ElectionId = electionId,
                PositionId = positionId
            };

            var created = await _repository.AddAsync(electionPosition);

            return created != null
                ? (true, "Puesto añadido exitosamente a la elección")
                : (false, "Error al añadir el puesto a la elección");
        }

        public async Task<(bool Success, string Message)> RemovePositionFromElectionAsync(int electionPositionId)
        {
            
            var electionPosition = await _repository.GetByIdAsync(electionPositionId);
            if (electionPosition == null)
                return (false, "La relación entre elección y puesto no existe");

            
            var hasCandidates = await _electionCandidateRepository.ExistsAsync(ec =>
                ec.ElectionPositionId == electionPositionId);

            if (hasCandidates)
                return (false, "No se puede eliminar el puesto porque tiene candidatos asociados");

            
            var success = await _repository.DeleteAsync(electionPositionId);

            return success
                ? (true, "Puesto eliminado exitosamente de la elección")
                : (false, "Error al eliminar el puesto de la elección");
        }
    }
}