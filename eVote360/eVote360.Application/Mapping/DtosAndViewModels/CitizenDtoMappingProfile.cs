using AutoMapper;
using eVote360.Application.Dtos.Citizen;
using eVote360.Application.ViewModels.Citizen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class CitizenDtoMappingProfile : Profile
    {
        public CitizenDtoMappingProfile()
        {
            // DTO to ViewModel mappings
            CreateMap<CitizenDto, CitizenViewModel>()
                .ReverseMap();

            CreateMap<CreateCitizenDto, CreateCitizenViewModel>()
                .ReverseMap();

            CreateMap<UpdateCitizenDto, EditCitizenViewModel>()
                .ReverseMap();
        }
    }
}
