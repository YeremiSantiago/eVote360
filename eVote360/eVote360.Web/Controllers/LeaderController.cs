using AutoMapper;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.Leader;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "PoliticalLeader")]
    public class LeaderController : Controller
    {
        private readonly ILeaderPartyAssignmentService _leaderPartyAssignmentService;
        private readonly IPoliticalPartyService _politicalPartyService;
        private readonly ICandidateService _candidateService;
        private readonly ICandidatePartyService _candidatePartyService;
        private readonly IAllianceRequestService _allianceRequestService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public LeaderController(
            ILeaderPartyAssignmentService leaderPartyAssignmentService,
            IPoliticalPartyService politicalPartyService,
            ICandidateService candidateService,
            ICandidatePartyService candidatePartyService,
            IAllianceRequestService allianceRequestService,
            IUserService userService,
            IMapper mapper)
        {
            _leaderPartyAssignmentService = leaderPartyAssignmentService;
            _politicalPartyService = politicalPartyService;
            _candidateService = candidateService;
            _candidatePartyService = candidatePartyService;
            _allianceRequestService = allianceRequestService;
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (!await _leaderPartyAssignmentService.HasLeaderPartyAssignmentAsync(userId))
            {
                return RedirectToAction("AccessDenied", "Home", new { message = "No tienes un partido político asignado." });
            }

            var assignments = await _leaderPartyAssignmentService.GetLeaderAssignmentsInfoAsync();
            var assignment = assignments.FirstOrDefault(a => a.UserId == userId);

            if (assignment == null)
            {
                return RedirectToAction("AccessDenied", "Home", new { message = "No se encontró información de tu partido político." });
            }

            var party = await _politicalPartyService.GetByIdDtoAsync(assignment.PartyId);

            if (party == null)
            {
                return RedirectToAction("AccessDenied", "Home", new { message = "No se encontró información de tu partido político." });
            }

            var candidates = await _candidateService.GetCandidatesByPartyDtosAsync(assignment.PartyId);
            var activeCandidates = candidates.Count(c => c.ActiveState);
            var inactiveCandidates = candidates.Count(c => !c.ActiveState);

            var candidatesWithPosition = candidates.Count(c => c.PositionId != null);
            
            var alliances = await _allianceRequestService.GetApprovedAlliancesByPartyDtosAsync(assignment.PartyId);
            var pendingRequests = await _allianceRequestService.GetPendingRequestsForPartyDtosAsync(assignment.PartyId);

            var viewModel = new LeaderDashboardViewModel
            {
                PartyId = party.Id,
                PartyName = party.Name,
                PartyAcronym = party.Acronym,
                PartyLogo = party.LogoUrl,
                ActiveCandidates = activeCandidates,
                InactiveCandidates = inactiveCandidates,
                TotalAlliances = alliances.Count(),
                PendingAllianceRequests = pendingRequests.Count(),
                CandidatesWithPositions = candidatesWithPosition
            };

            return View(viewModel);
        }
    }
}

