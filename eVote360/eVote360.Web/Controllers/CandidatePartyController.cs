using AutoMapper;
using eVote360.Application.Dtos.CandidateParty;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.Candidate;
using eVote360.Application.ViewModels.CandidateParty;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "PoliticalLeader")]
    public class CandidatePartyController : Controller
    {
        private readonly ICandidatePartyService _candidatePartyService;
        private readonly ICandidateService _candidateService;
        private readonly IElectivePositionService _electivePositionService;
        private readonly IPoliticalPartyService _politicalPartyService;
        private readonly ILeaderPartyAssignmentService _leaderPartyAssignmentService;
        private readonly IElectionService _electionService;
        private readonly IMapper _mapper;
        private readonly ILogger<CandidatePartyController> _logger;

        public CandidatePartyController(
            ICandidatePartyService candidatePartyService,
            ICandidateService candidateService,
            IElectivePositionService electivePositionService,
            IPoliticalPartyService politicalPartyService,
            ILeaderPartyAssignmentService leaderPartyAssignmentService,
            IElectionService electionService,
            IMapper mapper,
            ILogger<CandidatePartyController> logger)
        {
            _candidatePartyService = candidatePartyService;
            _candidateService = candidateService;
            _electivePositionService = electivePositionService;
            _politicalPartyService = politicalPartyService;
            _leaderPartyAssignmentService = leaderPartyAssignmentService;
            _electionService = electionService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.CanModify = !await _electionService.HasActiveElectionAsync();

            int? partyId = null;

            bool isLeader = User.IsInRole("PoliticalLeader") || User.IsInRole("Dirigente");

            if (isLeader)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var assignments = await _leaderPartyAssignmentService.GetLeaderAssignmentsInfoAsync();
                var assignment = assignments.FirstOrDefault(a => a.UserId == userId);

                if (assignment == null)
                {
                    TempData["ErrorMessage"] = "No tienes un partido político asignado.";
                    return View(new List<CandidatePartyViewModel>());
                }

                partyId = assignment.PartyId;
            }

            List<CandidatePartyViewModel> viewModels = new();

            if (partyId.HasValue)
            {
                var positionsInfo = await _candidatePartyService.GetCandidatePositionInfoAsync(partyId.Value);

                viewModels = positionsInfo.Select(p => new CandidatePartyViewModel
                {
                    Id = p.AssignmentId,
                    CandidateName = p.CandidateName,
                    PartyName = p.PartyName,
                    PositionName = p.PositionName,
                    ActiveState = true,
                    CandidateId = p.CandidateId,
                    PartyId = p.PartyId,
                    PositionId = p.PositionId
                }).ToList();
            }
            else
            {
                var allDtos = await _candidatePartyService.GetAllDtosAsync();
                var assignedDtos = allDtos.Where(a => a.PositionId.HasValue && a.PositionId.Value > 0);

                viewModels = assignedDtos.Select(a => new CandidatePartyViewModel
                {
                    Id = a.Id,
                    CandidateName = a.CandidateName ?? "",
                    PartyName = a.PartyName ?? "",
                    PositionName = a.PositionName ?? "",
                    ActiveState = a.ActiveState,
                    CandidateId = a.CandidateId,
                    PartyId = a.PartyId,
                    PositionId = a.PositionId ?? 0
                }).ToList();
            }

            _logger.LogDebug("Index returned {Count} assignments (partyId={PartyId})", viewModels.Count, partyId);
            return View(viewModels);
        }

        public async Task<IActionResult> Create()
        {
            if (await _electionService.HasActiveElectionAsync())
            {
                TempData["ErrorMessage"] = "No se pueden asignar candidatos mientras hay una elección activa.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new CreateCandidatePartyViewModel();

            bool isLeader = User.IsInRole("PoliticalLeader") || User.IsInRole("Dirigente");

            if (isLeader)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var assignments = await _leaderPartyAssignmentService.GetLeaderAssignmentsInfoAsync();
                var assignment = assignments.FirstOrDefault(a => a.UserId == userId);

                if (assignment == null)
                {
                    TempData["ErrorMessage"] = "No tienes un partido político asignado.";
                    return RedirectToAction(nameof(Index));
                }

                var candidates = await _candidatePartyService.GetAvailableCandidatesForAssignmentAsync(assignment.PartyId);
                viewModel.PartyId = assignment.PartyId;
                viewModel.PartyName = assignment.PartyName;

                var positionsDict = (await _electivePositionService.GetActivePositionsDtosAsync())
                    .ToDictionary(p => p.Id, p => p.Name);

                viewModel.AvailableCandidates = candidates.Select(c => new eVote360.Application.DropDownItem
                {
                    Id = c.CandidateId,
                    Name = c.IsFromAlliance
                        ? (c.CurrentPositionId.HasValue && positionsDict.TryGetValue(c.CurrentPositionId.Value, out var posName)
                            ? $"{c.CandidateName} — {posName} (Aliado de {c.OriginalPartyName})"
                            : $"{c.CandidateName} (Aliado de {c.OriginalPartyName})")
                        : (c.CurrentPositionId.HasValue && positionsDict.TryGetValue(c.CurrentPositionId.Value, out var posOwn)
                            ? $"{c.CandidateName} — {posOwn}"
                            : c.CandidateName)
                }).ToList();

            
                var groups = new Dictionary<string, SelectListGroup>(StringComparer.OrdinalIgnoreCase);
                var selectItems = new List<SelectListItem>();

                foreach (var c in candidates)
                {
                    var groupName = c.IsFromAlliance ? (string.IsNullOrWhiteSpace(c.OriginalPartyName) ? "Partidos aliados" : c.OriginalPartyName) : "Propios";
                    if (!groups.TryGetValue(groupName, out var grp))
                    {
                        grp = new SelectListGroup { Name = groupName };
                        groups[groupName] = grp;
                    }

                    selectItems.Add(new SelectListItem
                    {
                        Value = c.CandidateId.ToString(),
                        Text = c.IsFromAlliance ? $"{c.CandidateName} (Aliado de {c.OriginalPartyName})" : c.CandidateName,
                        Group = grp
                    });
                }

                ViewBag.CandidatesSelectList = selectItems;
                ViewBag.CandidatesCount = selectItems.Count;

                _logger.LogDebug("Mapped {Count} candidates to dropdown: {Names}",
                    viewModel.AvailableCandidates.Count,
                    string.Join(", ", viewModel.AvailableCandidates.Select(x => x.Name)));

                var positions = await _electivePositionService.GetActivePositionsDtosAsync();
                viewModel.AvailablePositions = new List<eVote360.Application.DropDownItem>();
                foreach (var p in positions)
                {
                    var occupied = await _candidatePartyService.IsPositionOccupiedInPartyAsync(p.Id, assignment.PartyId);
                    if (!occupied)
                    {
                        viewModel.AvailablePositions.Add(new eVote360.Application.DropDownItem { Id = p.Id, Name = p.Name });
                    }
                }

                _logger.LogDebug("Create GET for leader partyId={PartyId}: candidates={Count}, positions={PositionsCount}",
                    assignment.PartyId, viewModel.AvailableCandidates.Count, viewModel.AvailablePositions.Count);
            }
            else
            {
                var parties = await _politicalPartyService.GetActivePartiesDtosAsync();
                viewModel.AvailableParties = parties.Select(p => new eVote360.Application.DropDownItem
                {
                    Id = p.Id,
                    Name = $"{p.Name} ({p.Acronym})"
                }).ToList();

                var positions = await _electivePositionService.GetActivePositionsDtosAsync();
                viewModel.AvailablePositions = positions.Select(p => new eVote360.Application.DropDownItem
                {
                    Id = p.Id,
                    Name = p.Name
                }).ToList();
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCandidatePartyViewModel viewModel)
        {
            _logger.LogInformation("Create POST called: CandidateId={CandidateId}, PartyId={PartyId}, PositionId={PositionId}",
                viewModel?.CandidateId, viewModel?.PartyId, viewModel?.PositionId);

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                _logger.LogWarning("ModelState invalid: {Errors}", string.Join(" | ", errors));
                await LoadDropdownsForCreateAsync(viewModel, viewModel.PartyId);
                return View(viewModel);
            }

            if (await _electionService.HasActiveElectionAsync())
            {
                TempData["ErrorMessage"] = "No se pueden asignar candidatos mientras hay una elección activa.";
                return RedirectToAction(nameof(Index));
            }

            bool isLeader = User.IsInRole("PoliticalLeader") || User.IsInRole("Dirigente");

            if (isLeader)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var assignments = await _leaderPartyAssignmentService.GetLeaderAssignmentsInfoAsync();
                var assignment = assignments.FirstOrDefault(a => a.UserId == userId);

                if (assignment == null || assignment.PartyId != viewModel.PartyId)
                {
                    ModelState.AddModelError("", "No puedes asignar candidatos a este partido político.");
                    await LoadDropdownsForCreateAsync(viewModel, assignment?.PartyId ?? viewModel.PartyId);
                    return View(viewModel);
                }
            }

            var (canAssign, message) = await _candidatePartyService.CanAssignCandidateToPositionAsync(
                viewModel.CandidateId,
                viewModel.PositionId ?? 0,
                viewModel.PartyId);

            _logger.LogDebug("CanAssignCandidateToPositionAsync returned CanAssign={CanAssign}, Message={Message}", canAssign, message);

            if (!canAssign)
            {
                if (message.Contains("ya está asignado"))
                    message = "Este candidato ya está asignado a un puesto dentro del partido.";
                else if (message.Contains("debe aspirar al mismo puesto"))
                    message = "Este candidato en su partido de origen aspira a un puesto diferente al seleccionado.";

                ModelState.AddModelError("", message);
                await LoadDropdownsForCreateAsync(viewModel, viewModel.PartyId);
                return View(viewModel);
            }

            var createDto = new CreateCandidatePartyDto
            {
                CandidateId = viewModel.CandidateId,
                PartyId = viewModel.PartyId,
                PositionId = viewModel.PositionId
            };

            _logger.LogDebug("Calling CreateCandidatePartyDtoAsync with DTO {@Dto}", createDto);

            var (success, resultMessage, _) = await _candidatePartyService.CreateCandidatePartyDtoAsync(createDto);

            _logger.LogInformation("CreateCandidatePartyDtoAsync result: Success={Success}, Message={Message}", success, resultMessage);

            if (success)
            {
    
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", resultMessage);

            await LoadDropdownsForCreateAsync(viewModel, viewModel.PartyId);
            return View(viewModel);
        }

        private async Task LoadDropdownsForCreateAsync(CreateCandidatePartyViewModel viewModel, int partyId)
        {
            var availableCandidates = await _candidatePartyService.GetAvailableCandidatesForAssignmentAsync(partyId);

            viewModel.AvailableCandidates = availableCandidates.Select(c => new eVote360.Application.DropDownItem
            {
                Id = c.CandidateId,
                Name = c.IsFromAlliance ? $"{c.CandidateName} (Aliado de {c.OriginalPartyName})" : c.CandidateName
            }).ToList();

            var groups = new Dictionary<string, SelectListGroup>(StringComparer.OrdinalIgnoreCase);
            var selectItems = new List<SelectListItem>();

            foreach (var c in availableCandidates)
            {
                var groupName = c.IsFromAlliance ? (string.IsNullOrWhiteSpace(c.OriginalPartyName) ? "Partidos aliados" : c.OriginalPartyName) : "Propios";
                if (!groups.TryGetValue(groupName, out var grp))
                {
                    grp = new SelectListGroup { Name = groupName };
                    groups[groupName] = grp;
                }

                selectItems.Add(new SelectListItem
                {
                    Value = c.CandidateId.ToString(),
                    Text = c.IsFromAlliance ? $"{c.CandidateName} (Aliado de {c.OriginalPartyName})" : c.CandidateName,
                    Group = grp
                });
            }

            ViewBag.CandidatesSelectList = selectItems;
            ViewBag.CandidatesCount = selectItems.Count;

            var positions = await _electivePositionService.GetActivePositionsDtosAsync();
            viewModel.AvailablePositions = new List<eVote360.Application.DropDownItem>();
            foreach (var p in positions)
            {
                var occupied = await _candidatePartyService.IsPositionOccupiedInPartyAsync(p.Id, partyId);
                if (!occupied)
                {
                    viewModel.AvailablePositions.Add(new eVote360.Application.DropDownItem { Id = p.Id, Name = p.Name });
                }
            }

            if (!(User.IsInRole("PoliticalLeader") || User.IsInRole("Dirigente")))
            {
                var parties = await _politicalPartyService.GetActivePartiesDtosAsync();
                viewModel.AvailableParties = parties.Select(p => new eVote360.Application.DropDownItem
                {
                    Id = p.Id,
                    Name = $"{p.Name} ({p.Acronym})"
                }).ToList();
            }
        }

        public async Task<IActionResult> Remove(int id)
        {
            if (await _electionService.HasActiveElectionAsync())
            {
                TempData["ErrorMessage"] = "No se pueden modificar asignaciones mientras hay una elección activa.";
                return RedirectToAction(nameof(Index));
            }

            var assignmentDto = await _candidatePartyService.GetByIdDtoAsync(id);
            if (assignmentDto == null)
            {
                return NotFound();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var assignments = await _leaderPartyAssignmentService.GetLeaderAssignmentsInfoAsync();
            var assignment = assignments.FirstOrDefault(a => a.UserId == userId);

            if (assignment == null || assignment.PartyId != assignmentDto.PartyId)
            {
                TempData["ErrorMessage"] = "No tienes permiso para modificar esta asignación.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = _mapper.Map<CandidatePartyViewModel>(assignmentDto);
            return View(viewModel);
        }

        [HttpPost, ActionName("Remove")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveConfirmed(int id)
        {
            if (await _electionService.HasActiveElectionAsync())
            {
                TempData["ErrorMessage"] = "No se pueden modificar asignaciones mientras hay una elección activa.";
                return RedirectToAction(nameof(Index));
            }

            var (success, message) = await _candidatePartyService.RemoveAssignmentAsync(id);

            if (success)
                TempData["SuccessMessage"] = message;
            else
                TempData["ErrorMessage"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
