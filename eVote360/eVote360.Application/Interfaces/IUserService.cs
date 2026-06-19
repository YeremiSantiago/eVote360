using eVote360.Application.Dtos.User;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Application.Interfaces
{
    public interface IUserService : IGenericService<User>
    {
        
        Task<UserDto> GetByIdDtoAsync(int id);
        Task<IEnumerable<UserDto>> GetAllDtosAsync();
        Task<(bool Success, string Message, UserDto User)> CreateUserDtoAsync(CreateUserDto createDto);
        Task<(bool Success, string Message)> UpdateUserDtoAsync(UpdateUserDto updateDto);
        
        
        Task<(bool isValid, UserDto user)> ValidateUserCredentialsAsync(string username, string password);
        
        Task<(bool Success, string Message, User User)> AuthenticateAsync(string username, string password);
        
        
        Task<bool> UsernameExistsAsync(string username, int excludeUserId = 0);
        Task<bool> CanModifyUsersAsync();
        Task<(bool success, string message)> SetUserStatusAsync(int id, bool activeState);
        Task<(bool Success, string Message)> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        
        
        Task<PoliticalParty> GetPoliticalLeaderPartyAsync(int userId);
        Task<bool> IsPoliticalLeaderWithPartyAsync(int userId);
        Task<IEnumerable<UserDto>> GetUsersByRoleDtoAsync(Role role);
        
        
        Task<(bool Success, string Message, User User)> CreateUserAsync(User user, string password);
        Task<(bool Success, string Message)> UpdateUserAsync(User user, string newPassword = null);
    }
}
