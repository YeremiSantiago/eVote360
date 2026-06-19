using eVote360.Domain.Interfaces;
using eVote360.Persistence.Context;
using eVote360.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Persistence.DependencyInjection
{
    public static class ServicesRegistration
    {
        public static void AddPersistenceLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            // Contexts
            var connectionString = config.GetConnectionString("DefaultConnection");
            services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(connectionString,
            m => m.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)),
            ServiceLifetime.Transient);

            //IOC Repositories
            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddTransient<IAllianceRequestRepository, AllianceRequestRepository>();
            services.AddTransient<ICandidatePartyRepository, CandidatePartyRepository>();
            services.AddTransient<ICandidateRepository, CandidateRepository>();
            services.AddTransient<ICitizenRepository, CitizenRepository>();
            services.AddTransient<IElectionCandidateRepository, ElectionCandidateRepository>();
            services.AddTransient<IElectionPositionRepository, ElectionPositionRepository>();
            services.AddTransient<IElectionRepository, ElectionRepository>();
            services.AddTransient<IElectivePositionRepository, ElectivePositionRepository>();
            services.AddTransient<ILeaderPartyAssignmentRepository, LeaderPartyAssignmentRepository>();
            services.AddTransient<IPoliticalPartyRepository, PoliticalPartyRepository>();
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IVoteRepository, VoteRepository>();


        }
    }
}
