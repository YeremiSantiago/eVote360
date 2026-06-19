using AutoMapper;
using eVote360.Application.Dtos.Candidate;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.Candidate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "PoliticalLeader")]
    public class CandidateController : Controller
    {
        private readonly ICandidateService _candidateService;
        private readonly IPoliticalPartyService _politicalPartyService;
        private readonly ILeaderPartyAssignmentService _leaderPartyAssignmentService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IMapper _mapper;
        private readonly ILogger<CandidateController> _logger;

        public CandidateController(
            ICandidateService candidateService,
            IPoliticalPartyService politicalPartyService,
            ILeaderPartyAssignmentService leaderPartyAssignmentService,
            IWebHostEnvironment webHostEnvironment,
            IMapper mapper,
            ILogger<CandidateController> logger)
        {
            _candidateService = candidateService;
            _politicalPartyService = politicalPartyService;
            _leaderPartyAssignmentService = leaderPartyAssignmentService;
            _webHostEnvironment = webHostEnvironment;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.HasActiveElection = !await _candidateService.CanModifyCandidatesAsync();

            IEnumerable<CandidateDto> candidateDtos;

            if (User.IsInRole("Admin"))
            {
                candidateDtos = await _candidateService.GetAllDtosAsync();
            }
            else
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var assignments = await _leaderPartyAssignmentService.GetLeaderAssignmentsInfoAsync();
                var assignment = assignments.FirstOrDefault(a => a.UserId == userId);

                if (assignment == null)
                {
                    TempData["ErrorMessage"] = "No tienes un partido político asignado.";
                    return View(new List<CandidateViewModel>());
                }

                candidateDtos = await _candidateService.GetCandidatesByPartyDtosAsync(assignment.PartyId);
            }

            foreach (var dto in candidateDtos)
            {
                if (dto.PositionId.HasValue)
                    ViewData[$"PositionName_{dto.Id}"] = dto.PositionName;
            }

            var viewModels = _mapper.Map<IEnumerable<CandidateViewModel>>(candidateDtos);
            return View(viewModels);
        }

        public async Task<IActionResult> Create()
        {
            if (!await _candidateService.CanModifyCandidatesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden crear candidatos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("PoliticalLeader"))
            {
                var viewModel = new CreateCandidateViewModel();
                return View("CreateForLeader", viewModel);
            }
            else
            {
                var activeParties = await _politicalPartyService.GetActivePartiesDtosAsync();
                var available = activeParties
                    .Select(p => new DropDownItem { Id = p.Id, Name = p.Name })
                    .ToList();

                var viewModel = new CreateCandidateViewModel
                {
                    AvailableParties = available
                };

                return View(viewModel);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCandidateViewModel viewModel)
        {
            if (!User.IsInRole("PoliticalLeader"))
            {
                if (!viewModel.PartyId.HasValue || viewModel.PartyId.Value <= 0)
                {
                    ModelState.AddModelError("PartyId", "Debe seleccionar un partido político");
                }
            }

            if (ModelState.IsValid)
            {
                string photoUrl = null;
                if (viewModel.Photo != null)
                {
                    photoUrl = await SavePhotoAsync(viewModel.Photo);
                }

                var createDto = _mapper.Map<CreateCandidateDto>(viewModel);

                if (User.IsInRole("PoliticalLeader"))
                {
                    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    var assignments = await _leaderPartyAssignmentService.GetLeaderAssignmentsInfoAsync();
                    var assignment = assignments.FirstOrDefault(a => a.UserId == userId);

                    if (assignment == null)
                    {
                        ModelState.AddModelError("", "No tienes un partido político asignado.");
                        if (photoUrl != null) DeletePhoto(photoUrl);
                        return View("CreateForLeader", viewModel);
                    }

                    createDto.PartyId = assignment.PartyId;
                }
                else if (viewModel.PartyId.HasValue)
                {
                    createDto.PartyId = viewModel.PartyId.Value;
                }

                var (success, message, candidateDto) = await _candidateService.CreateCandidateDtoAsync(createDto, photoUrl);

                if (success)
                {
                    TempData["SuccessMessage"] = message;
                    return RedirectToAction(nameof(Index));
                }

                if (photoUrl != null)
                    DeletePhoto(photoUrl);

                ModelState.AddModelError("", message);
            }

            if (!User.IsInRole("PoliticalLeader"))
            {
                var activeParties = await _politicalPartyService.GetActivePartiesDtosAsync();
                viewModel.AvailableParties = activeParties.Select(p => new DropDownItem { Id = p.Id, Name = p.Name }).ToList();
                return View(viewModel);
            }
            else
            {
                return View("CreateForLeader", viewModel);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!await _candidateService.CanModifyCandidatesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden editar candidatos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var candidateDto = await _candidateService.GetByIdDtoAsync(id);
            if (candidateDto == null)
            {
                return NotFound();
            }

            if (User.IsInRole("PoliticalLeader"))
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var assignments = await _leaderPartyAssignmentService.GetLeaderAssignmentsInfoAsync();
                var assignment = assignments.FirstOrDefault(a => a.UserId == userId);

                if (assignment == null)
                {
                    TempData["ErrorMessage"] = "No tienes un partido político asignado.";
                    return RedirectToAction(nameof(Index));
                }

                var candidateParty = candidateDto.Parties?.FirstOrDefault();
                if (candidateParty == null || candidateParty.PartyId != assignment.PartyId)
                {
                    TempData["ErrorMessage"] = "No tienes permisos para editar este candidato.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var viewModel = _mapper.Map<EditCandidateViewModel>(candidateDto);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditCandidateViewModel viewModel)
        {
            _logger.LogInformation("Edit POST called. RouteId={Id}, ViewModelId={ViewModelId}", id, viewModel?.Id);

            if (viewModel == null)
            {
                _logger.LogWarning("Edit POST - incoming viewModel is null.");
                return BadRequest();
            }

            if (id != viewModel.Id)
            {
                _logger.LogWarning("Edit POST - id mismatch. RouteId={Id}, ViewModelId={ViewModelId}", id, viewModel.Id);
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                _logger.LogWarning("Edit POST - ModelState invalid. Errors: {Errors}", string.Join(" | ", errors));
                return View(viewModel);
            }

            string photoUrl = null;

            if (viewModel.ChangePhoto && viewModel.NewPhoto != null)
            {
                try
                {
                    photoUrl = await SavePhotoAsync(viewModel.NewPhoto);
                    _logger.LogInformation("New photo saved at {PhotoUrl}", photoUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving new photo");
                    ModelState.AddModelError("", "Error al guardar la nueva foto.");
                    return View(viewModel);
                }

                if (!string.IsNullOrEmpty(photoUrl) && !string.IsNullOrEmpty(viewModel.CurrentPhotoUrl))
                {
                    DeletePhoto(viewModel.CurrentPhotoUrl);
                    _logger.LogInformation("Old photo deleted: {OldPhoto}", viewModel.CurrentPhotoUrl);
                }
            }

            var updateDto = _mapper.Map<UpdateCandidateDto>(viewModel);
            _logger.LogInformation("Calling UpdateCandidateDtoAsync for candidate {CandidateId}", updateDto.Id);

            var (success, message) = await _candidateService.UpdateCandidateDtoAsync(updateDto, photoUrl);

            _logger.LogInformation("Update result - Success: {Success}, Message: {Message}", success, message);

            if (success)
            {
                TempData["SuccessMessage"] = "Los datos se actualizaron correctamente";
                _logger.LogInformation("TempData[SuccessMessage] set and redirecting to Index");
                return RedirectToAction(nameof(Index));
            }

            if (photoUrl != null)
            {
                DeletePhoto(photoUrl);
                _logger.LogInformation("Deleted uploaded photo due to failure: {PhotoUrl}", photoUrl);
            }

            ModelState.AddModelError("", message);
            _logger.LogWarning("Update failed, returning view with ModelState error: {Message}", message);

            return View(viewModel);
        }

        public async Task<IActionResult> ChangeStatus(int id)
        {
            if (!await _candidateService.CanModifyCandidatesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden modificar candidatos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var candidateDto = await _candidateService.GetByIdDtoAsync(id);
            if (candidateDto == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<CandidateViewModel>(candidateDto);
            ViewBag.IsActivating = !candidateDto.ActiveState;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool activeState)
        {
            var (success, message) = await _candidateService.SetCandidateStatusAsync(id, activeState);

            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SavePhotoAsync(IFormFile photo)
        {
            if (photo == null || photo.Length == 0)
                return null;

            var uploadsRoot = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "candidates");
            Directory.CreateDirectory(uploadsRoot);
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(photo.FileName);
            var filePath = Path.Combine(uploadsRoot, fileName);
            using var fs = new FileStream(filePath, FileMode.Create);
            await photo.CopyToAsync(fs);


            
            return Path.Combine("uploads", "candidates", fileName).Replace("\\", "/");
        }

        private void DeletePhoto(string photoUrl)
        {
            if (string.IsNullOrEmpty(photoUrl))
            {
                return;
            }

            try
            {

                var relative = photoUrl.Replace("/", Path.DirectorySeparatorChar.ToString()).Replace("\\", Path.DirectorySeparatorChar.ToString());
                var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, relative);

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch
            {

            }
        }
    }
}
