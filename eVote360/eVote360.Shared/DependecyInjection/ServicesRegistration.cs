using eVote360.Application.Interfaces;
using eVote360.Domain.Settings;
using eVote360.Shared.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eVote360.Shared.DependecyInjection
{
    public static class ServicesRegistration
    {
        public static void AddSharedLayerIoc(this IServiceCollection services, IConfiguration config)
        {
            // Registrar configuración de correo
            services.Configure<MailSettings>(config.GetSection("MailSettings"));

            // Registrar servicio de correo
            services.AddScoped<IEmailService, EmailService>();
        }
    }
}
