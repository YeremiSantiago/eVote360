using AutoMapper;
using eVote360.Application.Dtos.User;
using eVote360.Application.Interfaces;
using eVote360.Application.Security;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eVote360.Application.Services
{
    public class UserService : GenericService<User>, IUserService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly ILeaderPartyAssignmentRepository _leaderPartyAssignmentRepository;
        private readonly IPoliticalPartyRepository _politicalPartyRepository;
        private readonly IMapper _mapper;

        public UserService(
            IGenericRepository<User> repository,
            IElectionRepository electionRepository,
            ILeaderPartyAssignmentRepository leaderPartyAssignmentRepository,
            IPoliticalPartyRepository politicalPartyRepository,
            IMapper mapper)
            : base(repository)
        {
            _electionRepository = electionRepository;
            _leaderPartyAssignmentRepository = leaderPartyAssignmentRepository;
            _politicalPartyRepository = politicalPartyRepository;
            _mapper = mapper;
        }

        public async Task<UserDto> GetByIdDtoAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;

            return _mapper.Map<UserDto>(entity);
        }

        public async Task<IEnumerable<UserDto>> GetAllDtosAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(entities);
        }

        public async Task<(bool Success, string Message, UserDto User)> CreateUserDtoAsync(CreateUserDto createDto)
        {
            if (createDto == null)
                return (false, "El DTO de creación no puede ser nulo", null);

            var user = _mapper.Map<User>(createDto);
            user.ActiveState = true;

            var (Success, Message, User) = await CreateUserAsync(user, createDto.Password);

            UserDto userDto = null;
            if (Success && User != null)
            {
                userDto = _mapper.Map<UserDto>(User);
            }

            return (Success, Message, userDto);
        }

        public async Task<(bool Success, string Message)> UpdateUserDtoAsync(UpdateUserDto updateDto)
        {
            if (updateDto == null)
                return (false, "El DTO de actualización no puede ser nulo");

            var user = _mapper.Map<User>(updateDto);

            return await UpdateUserAsync(user, updateDto.Password);
        }

        public async Task<IEnumerable<UserDto>> GetUsersByRoleDtoAsync(Role role)
        {
            var users = await _repository.FindAsync(u => u.Role == role);
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<(bool isValid, UserDto user)> ValidateUserCredentialsAsync(string username, string password)
        {       
            var (Success, Message, User) = await AuthenticateAsync(username, password);
            UserDto userDto = null;

            if (Success && User != null)
            {
                userDto = _mapper.Map<UserDto>(User);
            }

            return (Success, userDto);
        }

        public async Task<(bool Success, string Message, User User)> AuthenticateAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return (false, "El nombre de usuario y la contraseña son obligatorios", null);

            var user = await _repository.FirstOrDefaultAsync(u =>
                u.UserName.ToLower() == username.ToLower());

            if (user == null)
                return (false, "Credenciales inválidas", null);

            if (!user.ActiveState)
                return (false, "El usuario está inactivo", null);

            bool passwordMatches = false;

         
            if (!string.IsNullOrWhiteSpace(user.Password) && PasswordEncryption.VerifyPassword(password, user.Password))
            {
                passwordMatches = true;
            }
            else
            {
                
                if (!string.IsNullOrEmpty(user.Password) && user.Password == password)
                {
                    passwordMatches = true;
                    try
                    {
                        user.Password = PasswordEncryption.ComputeSha256Hash(password);
                        
                        await _repository.UpdateAsync(user);
                    }
                    catch
                    {
                       
                    }
                }
            }

            if (!passwordMatches)
                return (false, "Credenciales inválidas", null);

            if (user.Role == Role.PoliticalLeader && !await IsPoliticalLeaderWithPartyAsync(user.Id))
                return (false, "No tiene un partido político asignado. Por favor, póngase en contacto con un administrador.", null);

            return (true, "Autenticación exitosa", user);
        }

        public async Task<bool> UsernameExistsAsync(string username, int excludeUserId = 0)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            var user = await _repository.FirstOrDefaultAsync(u =>
                u.UserName.ToLower() == username.ToLower() &&
                (excludeUserId == 0 || u.Id != excludeUserId));

            return user != null;
        }

        public async Task<bool> CanModifyUsersAsync()
        {
            var activeElection = await _electionRepository.FirstOrDefaultAsync(e =>
                e.StateElection == StateElection.Inprogress);

            return activeElection == null;
        }

        public async Task<(bool Success, string Message, User User)> CreateUserAsync(User user, string password)
        {
            if (!await CanModifyUsersAsync())
                return (false, "No se pueden crear usuarios mientras hay una elección activa", null);

            if (string.IsNullOrWhiteSpace(user.FirstName))
                return (false, "El nombre del usuario es obligatorio", null);

            if (string.IsNullOrWhiteSpace(user.LastName))
                return (false, "El apellido del usuario es obligatorio", null);

            if (string.IsNullOrWhiteSpace(user.Email))
                return (false, "El correo electrónico es obligatorio", null);

            if (string.IsNullOrWhiteSpace(user.UserName))
                return (false, "El nombre de usuario es obligatorio", null);

            if (string.IsNullOrWhiteSpace(password))
                return (false, "La contraseña es obligatoria", null);

            if (user.Role != Role.Admin && user.Role != Role.PoliticalLeader)
                return (false, "El rol debe ser Administrador o Dirigente político", null);

            if (await UsernameExistsAsync(user.UserName))
                return (false, $"Ya existe un usuario con el nombre '{user.UserName}'", null);

          
            user.Password = PasswordEncryption.ComputeSha256Hash(password);
            user.ActiveState = true;

            var createdUser = await _repository.AddAsync(user);
            if (createdUser == null)
                return (false, "Error al crear el usuario", null);

            return (true, "Usuario creado exitosamente", createdUser);
        }

        public async Task<(bool Success, string Message)> UpdateUserAsync(User user, string newPassword = null)
        {
            if (!await CanModifyUsersAsync())
                return (false, "No se pueden editar usuarios mientras haya una elección activa");

            if (string.IsNullOrWhiteSpace(user.FirstName))
                return (false, "El nombre del usuario es obligatorio");

            if (string.IsNullOrWhiteSpace(user.LastName))
                return (false, "El apellido del usuario es obligatorio");

            if (string.IsNullOrWhiteSpace(user.Email))
                return (false, "El correo electrónico es obligatorio");

            if (string.IsNullOrWhiteSpace(user.UserName))
                return (false, "El nombre de usuario es obligatorio");

            var existingUser = await _repository.GetByIdAsync(user.Id);
            if (existingUser == null)
                return (false, "El usuario no existe");

            if (await UsernameExistsAsync(user.UserName, user.Id))
                return (false, $"Ya existe otro usuario con el nombre '{user.UserName}'");

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.UserName = user.UserName;
            existingUser.Role = user.Role;

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                existingUser.Password = PasswordEncryption.ComputeSha256Hash(newPassword);
            }

            var updated = await _repository.UpdateAsync(existingUser);
            if (!updated)
                return (false, "Error al actualizar el usuario");

            return (true, "Usuario actualizado exitosamente");
        }

        public async Task<(bool success, string message)> SetUserStatusAsync(int id, bool activeState)
        {
            if (!await CanModifyUsersAsync())
                return (false, "No se pueden modificar usuarios mientras hay una elección activa");

            var user = await _repository.GetByIdAsync(id);
            if (user == null)
                return (false, "El usuario no existe");

            user.ActiveState = activeState;
            var updated = await _repository.UpdateAsync(user);

            if (!updated)
                return (false, "Error al actualizar el estado del usuario");

            string action = activeState ? "activado" : "desactivado";
            return (true, $"Usuario {action} exitosamente");
        }

        public async Task<bool> IsPoliticalLeaderWithPartyAsync(int userId)
        {
            var user = await _repository.GetByIdAsync(userId);
            if (user == null || user.Role != Role.PoliticalLeader)
                return false;

            var assignment = await _leaderPartyAssignmentRepository.FirstOrDefaultAsync(lpa =>
                lpa.UserId == userId &&
                lpa.ActiveState);

            return assignment != null;
        }

        public async Task<PoliticalParty> GetPoliticalLeaderPartyAsync(int userId)
        {
            var assignment = await _leaderPartyAssignmentRepository.FirstOrDefaultAsync(lpa =>
                lpa.UserId == userId &&
                lpa.ActiveState);

            if (assignment == null)
                return null;

            return await _politicalPartyRepository.GetByIdAsync(assignment.PartyId);
        }

        public async Task<(bool Success, string Message)> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
                return (false, "La contraseña actual y la nueva contraseña son obligatorias");

            var user = await _repository.GetByIdAsync(userId);
            if (user == null)
                return (false, "Usuario no encontrado");

            if (!PasswordEncryption.VerifyPassword(currentPassword, user.Password))
                return (false, "La contraseña actual es incorrecta");

            user.Password = PasswordEncryption.ComputeSha256Hash(newPassword);

            var updated = await _repository.UpdateAsync(user);
            if (!updated)
                return (false, "Error al cambiar la contraseña");

            return (true, "Contraseña cambiada exitosamente");
        }

        public override Task<User> AddAsync(User user)
        {
            throw new InvalidOperationException("Utilice el método CreateUserAsync o CreateUserDtoAsync para crear usuarios");
        }

        public override async Task<bool> UpdateAsync(User user)
        {
            var (Success, _) = await UpdateUserAsync(user);
            return Success;
        }

        public override async Task<bool> SetActiveStateAsync(int id, bool activeState)
        {
            var (success, _) = await SetUserStatusAsync(id, activeState);
            return success;
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            return await SetActiveStateAsync(id, false);
        }
    }
}
