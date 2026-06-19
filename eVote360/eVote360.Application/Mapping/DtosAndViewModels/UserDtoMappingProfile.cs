using AutoMapper;
using eVote360.Application.Dtos.User;
using eVote360.Application.ViewModels.User;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class UserDtoMappingProfile : Profile
    {
        public UserDtoMappingProfile()
        {
            // Mapeo de UserDto a UserViewModel
            CreateMap<UserDto, UserViewModel>();
            
            // Mapeo de UserDto a EditUserViewModel
            CreateMap<UserDto, EditUserViewModel>();
            
            // Mapeo de CreateUserViewModel a CreateUserDto
            CreateMap<CreateUserViewModel, CreateUserDto>();
            
            // Mapeo de EditUserViewModel a UpdateUserDto
            CreateMap<EditUserViewModel, UpdateUserDto>();
        }
    }
}
