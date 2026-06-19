using AutoMapper;
using eVote360.Application.Dtos.ElectivePosition;
using eVote360.Application.ViewModels.ElectivePosition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Mapping.DtosAndViewModels
{
    public class ElectivePositionDtoMappingProfile : Profile
    {
        public ElectivePositionDtoMappingProfile()
        {
            // DTO to ViewModel mappings
            CreateMap<ElectivePositionDto, ElectivePositionViewModel>()
                .ReverseMap();

            CreateMap<CreateElectivePositionDto, CreateElectivePositionViewModel>()
                .ReverseMap();

            CreateMap<UpdateElectivePositionDto, EditElectivePositionViewModel>()
                .ReverseMap();

            
            CreateMap<ElectivePositionDto, EditElectivePositionViewModel>()
                .ReverseMap();
        }
    }
}
