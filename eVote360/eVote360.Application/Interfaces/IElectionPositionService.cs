using eVote360.Application.Interfaces;
using eVote360.Domain.Entities;

public interface IElectionPositionService : IGenericService<ElectionPosition>
{
    Task<IEnumerable<ElectionPosition>> GetPositionsByElectionAsync(int electionId);
    Task<int> GetTotalCandidatesForPositionAsync(int electionPositionId);
    Task<(bool Success, string Message)> AddPositionToElectionAsync(int electionId, int positionId);
    Task<(bool Success, string Message)> RemovePositionFromElectionAsync(int electionPositionId);
}