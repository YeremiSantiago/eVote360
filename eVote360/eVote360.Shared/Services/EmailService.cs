using eVote360.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using eVote360.Domain.Settings;
using eVote360.Application.Dtos.Vote;
using System.Text;

namespace eVote360.Shared.Services
{
    public class EmailService : IEmailService
    {
        private readonly MailSettings _mailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<MailSettings> mailSettings, ILogger<EmailService> logger)
        {
            _mailSettings = mailSettings.Value;
            _logger = logger;
        }

        public async Task<bool> SendVotingSummaryAsync(string to, string citizenName, string electionName, List<VoteSummaryItemDto> voteItems)
        {
            try
            {
                var subject = $"Resumen de votación: {electionName}";
                var htmlBody = BuildVotingSummaryHtml(citizenName, electionName, voteItems);
                
                return await SendAsync(to, subject, htmlBody, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar resumen de votación a {To}", to);
                return false;
            }
        }

        private string BuildVotingSummaryHtml(string citizenName, string electionName, List<VoteSummaryItemDto> voteItems)
        {
            var sb = new StringBuilder();
            
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("    <meta charset='utf-8'>");
            sb.AppendLine("    <title>Resumen de Votación</title>");
            sb.AppendLine("    <style>");
            sb.AppendLine("        body { font-family: Arial, sans-serif; margin: 20px; }");
            sb.AppendLine("        .header { background-color: #007bff; color: white; padding: 20px; border-radius: 5px; }");
            sb.AppendLine("        .content { margin: 20px 0; }");
            sb.AppendLine("        table { width: 100%; border-collapse: collapse; margin: 20px 0; }");
            sb.AppendLine("        th, td { border: 1px solid #ddd; padding: 12px; text-align: left; }");
            sb.AppendLine("        th { background-color: #f8f9fa; font-weight: bold; }");
            sb.AppendLine("        .footer { margin-top: 30px; padding-top: 20px; border-top: 1px solid #ddd; }");
            sb.AppendLine("    </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            
          
            sb.AppendLine("    <div class='header'>");
            sb.AppendLine("        <h2>Resumen de su votación</h2>");
            sb.AppendLine("        <p>Sistema de Votación Electrónica eVote360</p>");
            sb.AppendLine("    </div>");
            
           
            sb.AppendLine("    <div class='content'>");
            sb.AppendLine($"        <p>Estimado(a) <strong>{citizenName}</strong>,</p>");
            sb.AppendLine($"        <p>Gracias por participar en la elección: <strong>{electionName}</strong>.</p>");
            sb.AppendLine("        <p>A continuación se presenta un resumen detallado de sus votos:</p>");
            
           
            sb.AppendLine("        <table>");
            sb.AppendLine("            <thead>");
            sb.AppendLine("                <tr>");
            sb.AppendLine("                    <th>Puesto Electivo</th>");
            sb.AppendLine("                    <th>Su Elección</th>");
            sb.AppendLine("                    <th>Fecha y Hora</th>");
            sb.AppendLine("                </tr>");
            sb.AppendLine("            </thead>");
            sb.AppendLine("            <tbody>");
            
            foreach (var item in voteItems)
            {
                
                var dateStr = item.VoteDate.ToString("dd/MM/yyyy HH:mm:ss");
                var candidateInfo = string.IsNullOrEmpty(item.CandidateInfo) ? "Voto en blanco" : item.CandidateInfo;
                
                sb.AppendLine("                <tr>");
                sb.AppendLine($"                    <td>{item.PositionName}</td>");
                sb.AppendLine($"                    <td>{candidateInfo}</td>");
                sb.AppendLine($"                    <td>{dateStr}</td>");
                sb.AppendLine("                </tr>");
            }
            
            sb.AppendLine("            </tbody>");
            sb.AppendLine("        </table>");
            sb.AppendLine("    </div>");
            
           
            sb.AppendLine("    <div class='footer'>");
            sb.AppendLine("        <p>Su participación en el proceso electoral es fundamental para nuestra democracia.</p>");
            sb.AppendLine("        <p><strong>Gracias por ejercer su derecho al voto.</strong></p>");
            sb.AppendLine("        <hr>");
            sb.AppendLine("        <p><em>Atentamente,<br>El equipo de eVote360<br>Sistema de Votación Electrónica</em></p>");
            sb.AppendLine("        <p style='font-size: 12px; color: #666;'>Este es un mensaje automático, por favor no responda a este correo.</p>");
            sb.AppendLine("    </div>");
            
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");
            
            return sb.ToString();
        }

        public async Task<bool> SendAsync(string to, string subject, string body, bool isHtml = true)
        {
            try
            {
                var email = CreateEmail(to, subject, body, isHtml);
                return await SendEmailAsync(email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar correo electrónico a {To}", to);
                return false;
            }
        }

        public async Task<bool> SendAsync(string to, string subject, string body, IEnumerable<string> attachments, bool isHtml = true)
        {
            try
            {
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.EmailFrom));
                email.To.Add(MailboxAddress.Parse(to));
                email.Subject = subject;

                var multipart = new Multipart("mixed");
                
                var textPart = new TextPart(isHtml ? "html" : "plain")
                {
                    Text = body
                };
                multipart.Add(textPart);

                foreach (var attachment in attachments)
                {
                    if (File.Exists(attachment))
                    {
                        var fileName = Path.GetFileName(attachment);
                        var attachmentPart = new MimePart()
                        {
                            Content = new MimeContent(File.OpenRead(attachment)),
                            ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                            ContentTransferEncoding = ContentEncoding.Base64,
                            FileName = fileName
                        };
                        multipart.Add(attachmentPart);
                    }
                }

                email.Body = multipart;
                
                return await SendEmailAsync(email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar correo electrónico con adjuntos a {To}", to);
                return false;
            }
        }

        public async Task<bool> SendAsync(string to, string subject, string body, string attachmentPath, bool isHtml = true)
        {
            if (string.IsNullOrEmpty(attachmentPath))
                return await SendAsync(to, subject, body, isHtml);
            
            return await SendAsync(to, subject, body, new[] { attachmentPath }, isHtml);
        }

        public async Task<bool> SendWithCopyAsync(string to, string cc, string subject, string body, bool isHtml = true)
        {
            return await SendWithCopiesAsync(to, new[] { cc }, subject, body, isHtml);
        }

        public async Task<bool> SendWithCopiesAsync(string to, IEnumerable<string> cc, string subject, string body, bool isHtml = true)
        {
            try
            {
                var email = CreateEmail(to, subject, body, isHtml);

                foreach (var copyEmail in cc)
                {
                    email.Cc.Add(MailboxAddress.Parse(copyEmail));
                }

                return await SendEmailAsync(email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar correo electrónico con copias a {To}", to);
                return false;
            }
        }

        private MimeMessage CreateEmail(string to, string subject, string body, bool isHtml)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.EmailFrom));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(isHtml ? "html" : "plain")
            {
                Text = body
            };

            return email;
        }

        private async Task<bool> SendEmailAsync(MimeMessage email)
        {
            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync(_mailSettings.SmtpHost, _mailSettings.SmtpPort, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_mailSettings.SmtpUser, _mailSettings.SmtpPass);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en la conexión SMTP al enviar correo: {Error}", ex.Message);
                return false;
            }
            finally
            {
                if (smtp.IsConnected)
                {
                    await smtp.DisconnectAsync(true);
                }
            }
        }
    }
}
