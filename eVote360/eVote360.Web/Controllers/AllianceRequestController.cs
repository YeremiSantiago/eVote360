using AutoMapper;
using eVote360.Application.Dtos.AllianceRequest;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.AllianceRequest;
using eVote360.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "PoliticalLeader")]
    public class AllianceRequestController : Controller
    {
        private readonly IAllianceRequestService _allianceRequestService;
        private readonly IPoliticalPartyService _politicalPartyService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public AllianceRequestController(
            IAllianceRequestService allianceRequestService,
            IPoliticalPartyService politicalPartyService,
            IUserService userService,
            IMapper mapper)
        {
            _allianceRequestService = allianceRequestService;
            _politicalPartyService = politicalPartyService;
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
                return RedirectToAction("AccessDenied", "Home");

            var userParty = await _userService.GetPoliticalLeaderPartyAsync(userId);
            if (userParty == null)
                return RedirectToAction("AccessDenied", "Home", new { message = "No tiene un partido político asignado." });

            var allianceDtos = await _allianceRequestService.GetAlliancesByPartyDtoAsync(userParty.Id);

            foreach (var dto in allianceDtos)
            {
                dto.IsRequester = dto.RequestingPartyId == userParty.Id;
                dto.IsRequested = dto.RequestedPartyId == userParty.Id;
            }

            var viewModels = _mapper.Map<List<AllianceRequestViewModel>>(allianceDtos);

            ViewBag.HasActiveElection = !await _allianceRequestService.CanModifyAlliancesAsync();
            ViewBag.CurrentPartyId = userParty.Id;

            return View(viewModels);
        }

        public async Task<IActionResult> Confirm(int id, StateAlliance response)
        {
            if (!await _allianceRequestService.CanModifyAlliancesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden responder solicitudes de alianza mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var allianceDto = await _allianceRequestService.GetByIdDtoAsync(id);
            if (allianceDto == null)
                return NotFound();

            var userId = GetCurrentUserId();
            if (userId == 0)
                return RedirectToAction("AccessDenied", "Home");

            var userParty = await _userService.GetPoliticalLeaderPartyAsync(userId);
            if (userParty == null || userParty.Id != allianceDto.RequestedPartyId)
                return RedirectToAction("AccessDenied", "Home", new { message = "No tiene permiso para responder a esta solicitud de alianza." });

            if (allianceDto.StateAlliance != StateAlliance.Pending)
            {
                TempData["ErrorMessage"] = "Esta solicitud ya ha sido respondida";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new RespondAllianceRequestViewModel
            {
                Id = allianceDto.Id,
                RequestingPartyName = $"{allianceDto.RequestingPartyName} ({allianceDto.RequestingPartyAcronym})",
                RequestedPartyName = $"{allianceDto.RequestedPartyName} ({allianceDto.RequestedPartyAcronym})",
                RequestDate = allianceDto.RequestDate,
                OriginalComments = allianceDto.Comments,
                Response = response
            };

            return View("Confirm", viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id, RespondAllianceRequestViewModel viewModel)
        {
            if (id != viewModel.Id)
                return NotFound();

            
            var allianceDto = await _allianceRequestService.GetByIdDtoAsync(id);
            if (allianceDto == null) return NotFound();

            var userId = GetCurrentUserId();
            var userParty = await _userService.GetPoliticalLeaderPartyAsync(userId);
            if (userParty == null || userParty.Id != allianceDto.RequestedPartyId)
                return RedirectToAction("AccessDenied", "Home", new { message = "No tiene permiso para responder a esta solicitud de alianza." });

            if (allianceDto.StateAlliance != StateAlliance.Pending)
            {
                TempData["ErrorMessage"] = "Esta solicitud ya ha sido respondida";
                return RedirectToAction(nameof(Index));
            }

            var respondDto = new RespondAllianceRequestDto
            {
                Id = viewModel.Id,
                Response = viewModel.Response,
                Comments = null
            };

            var (success, message) = await _allianceRequestService.RespondAllianceRequestAsync(id, respondDto);

            if (success)
            {
                var verb = viewModel.Response == StateAlliance.Accepted ? "aceptada" : "rechazada";
                TempData["SuccessMessage"] = $"Solicitud {verb} exitosamente";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

      
        public async Task<IActionResult> Create()
        {
            if (!await _allianceRequestService.CanModifyAlliancesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden crear solicitudes de alianza mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            if (userId == 0)
                return RedirectToAction("AccessDenied", "Home");

            var userParty = await _userService.GetPoliticalLeaderPartyAsync(userId);
            if (userParty == null)
                return RedirectToAction("AccessDenied", "Home", new { message = "No tiene un partido político asignado." });

            var activeParties = await _politicalPartyService.GetActivePartiesAsync();
            var availableParties = activeParties
                .Where(p => p.Id != userParty.Id)
                .Select(p => new CreateAllianceRequestViewModel.PartyDropdownItem
                {
                    Id = p.Id,
                    Name = p.Name,
                    Acronym = p.Acronym
                })
                .ToList();

            var existingAlliances = await _allianceRequestService.GetAlliancesByPartyAsync(userParty.Id);
            var filteredParties = new List<CreateAllianceRequestViewModel.PartyDropdownItem>();

            foreach (var party in availableParties)
            {
                bool hasActiveRequest = existingAlliances.Any(a =>
                    (a.RequestingPartyId == userParty.Id && a.RequestedPartyId == party.Id ||
                     a.RequestingPartyId == party.Id && a.RequestedPartyId == userParty.Id) &&
                    (a.StateAlliance == StateAlliance.Pending || a.StateAlliance == StateAlliance.Accepted));

                if (!hasActiveRequest)
                    filteredParties.Add(party);
            }

            var viewModel = new CreateAllianceRequestViewModel
            {
                AvailableParties = filteredParties
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAllianceRequestViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return RedirectToAction("AccessDenied", "Home");

                var userParty = await _userService.GetPoliticalLeaderPartyAsync(userId);
                if (userParty == null)
                    return RedirectToAction("AccessDenied", "Home", new { message = "No tiene un partido político asignado." });

                var createDto = _mapper.Map<CreateAllianceRequestDto>(viewModel);
                createDto.RequestingPartyId = userParty.Id;
                createDto.RequestDate = DateTime.Now;
                createDto.ActiveState = true;
                createDto.StateAlliance = StateAlliance.Pending;

                var (success, message) = await _allianceRequestService.CreateAllianceRequestAsync(createDto);

                if (success)
                {
                    TempData["SuccessMessage"] = "Solicitud de alianza creada exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", message);
            }

            var userId2 = GetCurrentUserId();
            var userParty2 = await _userService.GetPoliticalLeaderPartyAsync(userId2);
            var activeParties = await _politicalPartyService.GetActivePartiesAsync();

            viewModel.AvailableParties = activeParties
                .Where(p => p.Id != userParty2.Id)
                .Select(p => new CreateAllianceRequestViewModel.PartyDropdownItem
                {
                    Id = p.Id,
                    Name = p.Name,
                    Acronym = p.Acronym
                })
                .ToList();

            return View(viewModel);
        }

        public async Task<IActionResult> Respond(int id)
        {
            if (!await _allianceRequestService.CanModifyAlliancesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden responder solicitudes de alianza mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var allianceDto = await _allianceRequestService.GetByIdDtoAsync(id);
            if (allianceDto == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            if (userId == 0)
                return RedirectToAction("AccessDenied", "Home");

            var userParty = await _userService.GetPoliticalLeaderPartyAsync(userId);
            if (userParty == null || userParty.Id != allianceDto.RequestedPartyId)
                return RedirectToAction("AccessDenied", "Home", new { message = "No tiene permiso para responder a esta solicitud de alianza." });

            if (allianceDto.StateAlliance != StateAlliance.Pending)
            {
                TempData["ErrorMessage"] = "Esta solicitud ya ha sido respondida";
                return RedirectToAction(nameof(Index));
            }

            var respondDto = new RespondAllianceRequestDto
            {
                Id = allianceDto.Id,
                Response = StateAlliance.Pending,
                Comments = string.Empty
            };

            var viewModel = _mapper.Map<RespondAllianceRequestViewModel>(respondDto);
            viewModel.RequestingPartyName = $"{allianceDto.RequestingPartyName} ({allianceDto.RequestingPartyAcronym})";
            viewModel.RequestedPartyName = $"{allianceDto.RequestedPartyName} ({allianceDto.RequestedPartyAcronym})";
            viewModel.RequestDate = allianceDto.RequestDate;
            viewModel.OriginalComments = allianceDto.Comments;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Respond(int id, RespondAllianceRequestViewModel viewModel)
        {
            if (id != viewModel.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var userId = GetCurrentUserId();
                if (userId == 0)
                    return RedirectToAction("AccessDenied", "Home");

                var userParty = await _userService.GetPoliticalLeaderPartyAsync(userId);
                if (userParty == null)
                    return RedirectToAction("AccessDenied", "Home", new { message = "No tiene un partido político asignado." });

                var respondDto = _mapper.Map<RespondAllianceRequestDto>(viewModel);

                var (success, message) = await _allianceRequestService.RespondAllianceRequestAsync(id, respondDto);

                if (success)
                {
                    TempData["SuccessMessage"] = "Respuesta enviada exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", message);
            }

            return View(viewModel);
        }

        public async Task<IActionResult> Cancel(int id)
        {
            if (!await _allianceRequestService.CanModifyAlliancesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden cancelar solicitudes de alianza mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

           
            var allianceDto = await _allianceRequestService.GetByIdDtoAsync(id);
            if (allianceDto == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            if (userId == 0)
                return RedirectToAction("AccessDenied", "Home");

            var userParty = await _userService.GetPoliticalLeaderPartyAsync(userId);
            if (userParty == null || userParty.Id != allianceDto.RequestingPartyId)
                return RedirectToAction("AccessDenied", "Home", new { message = "No tiene permiso para cancelar esta solicitud de alianza." });

            if (allianceDto.StateAlliance != StateAlliance.Pending)
            {
                TempData["ErrorMessage"] = "Solo se pueden cancelar solicitudes pendientes";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = _mapper.Map<AllianceRequestViewModel>(allianceDto);
            return View(viewModel);
        }

        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(int id)
        {
            var (success, message) = await _allianceRequestService.CancelAllianceRequestAsync(id);

            if (success)
            {
                TempData["SuccessMessage"] = "Solicitud de alianza cancelada exitosamente";
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Index));
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            return 0;
        }
    }
}
