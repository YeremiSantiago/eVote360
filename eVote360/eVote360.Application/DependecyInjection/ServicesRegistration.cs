using AutoMapper;
using eVote360.Application.Interfaces;
using eVote360.Application.Mapping.DtosAndViewModels;
using eVote360.Application.Mapping.EntitiesAndDtos;
using eVote360.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace eVote360.Domain.DependecyInjection
{
    public static class ServicesRegistration
    {
        public static void AddApplicationLayerIoc(this IServiceCollection services)
        {
            // Configuración AutoMapper
            services.AddAutoMapper(cfg => {
                cfg.AddMaps(Assembly.GetExecutingAssembly());
            });

            // IOC Services 
            services.AddTransient(typeof(IGenericService<>), typeof(GenericService<>));
            services.AddTransient<IAllianceRequestService, AllianceRequestService>();
            services.AddTransient<ICandidatePartyService, CandidatePartyService>();
            services.AddTransient<ICandidateService, CandidateService>();
            services.AddTransient<ICitizenService, CitizenService>();
            services.AddTransient<IElectionService, ElectionService>();
            services.AddTransient<IElectionPositionService, ElectionPositionService>();
            services.AddTransient<IElectivePositionService, ElectivePositionService>();
            services.AddTransient<ILeaderPartyAssignmentService, LeaderPartyAssignmentService>();
            services.AddTransient<IPoliticalPartyService, PoliticalPartyService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IVoteService, VoteService>();
        }
    }
}
