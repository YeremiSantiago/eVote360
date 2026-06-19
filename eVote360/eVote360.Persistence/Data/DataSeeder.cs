using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using eVote360.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace eVote360.Persistence.Data
{
    public static class DataSeeder
    {
        public static async Task SeedDefaultDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

           
            var loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var logger = loggerFactory.CreateLogger("DataSeeder");

            try
            {
                await context.Database.MigrateAsync();

                
                await SeedDefaultAdminAsync(context, logger);

                logger.LogInformation("Datos iniciales cargados correctamente.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al crear datos iniciales");
                throw;
            }
        }

        private static async Task SeedDefaultAdminAsync(AppDbContext context, ILogger logger)
        {
           
            if (await context.Users.AnyAsync(u => u.Role == Role.Admin))
            {
                logger.LogInformation("Ya existe un administrador en la base de datos.");
                return;
            }

            
            var adminUser = new User
            {
                Id = 0, 
                FirstName = "Administrador",
                LastName = "Sistema",
                Email = "admin@evote360.local",
                UserName = "admin",
                Role = Role.Admin,
                ActiveState = true,
                Password = "Admin123!"
            };
            //Usuario : admin
            //Contraseña: Admin123!

            context.Users.Add(adminUser);
            await context.SaveChangesAsync();

            logger.LogInformation("Administrador por defecto creado: {UserName} - Contraseña (demo): Admin123!", adminUser.UserName);
        }
    }
}