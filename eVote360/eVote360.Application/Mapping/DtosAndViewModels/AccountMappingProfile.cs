using AutoMapper;
using eVote360.Application.Dtos.Account;
using eVote360.Application.ViewModels.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class AccountMappingProfile : Profile
    {
        public AccountMappingProfile()
        {
            // DTO to ViewModel mappings
            CreateMap<LoginDto, LoginViewModel>()
                .ReverseMap();
        }
    }
}
