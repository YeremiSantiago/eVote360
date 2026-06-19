using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Application.Dtos.Vote;

namespace eVote360.Application.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendAsync(string to, string subject, string body, bool isHtml = true);
        Task<bool> SendAsync(string to, string subject, string body, IEnumerable<string> attachments, bool isHtml = true);
        Task<bool> SendAsync(string to, string subject, string body, string attachmentPath, bool isHtml = true);
        Task<bool> SendWithCopyAsync(string to, string cc, string subject, string body, bool isHtml = true);
        Task<bool> SendWithCopiesAsync(string to, IEnumerable<string> cc, string subject, string body, bool isHtml = true);

        Task<bool> SendVotingSummaryAsync(string to, string citizenName, string electionName, List<VoteSummaryItemDto> voteItems);
    }
}
