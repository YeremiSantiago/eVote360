using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.Election;
using System.Threading.Tasks;
using eVote360.Application.Dtos.Election;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ElectionController : Controller
    {
        private readonly IElectionService _electionService;
        private readonly IElectivePositionService _electivePositionService;
        private readonly IElectionPositionService _electionPositionService;
        private readonly IVoteService _voteService;
        private readonly IMapper _mapper;
        private readonly ILogger<ElectionController> _logger;

        public ElectionController(
            IElectionService electionService,
            IElectivePositionService electivePositionService,
            IElectionPositionService electionPositionService,
            IVoteService voteService,
            IMapper mapper,
            ILogger<ElectionController> logger)
        {
            _electionService = electionService;
            _electivePositionService = electivePositionService;
            _electionPositionService = electionPositionService;
            _voteService = voteService;
            _mapper = mapper;
            _logger = logger;
        }

       
        public async Task<IActionResult> Index()
        {
            
            var electionDtos = await _electionService.GetAllDtosAsync();
            
            var viewModels = _mapper.Map<IEnumerable<ElectionViewModel>>(electionDtos);
            return View(viewModels);
        }

        
        public async Task<IActionResult> Details(int id)
        {
           
            var electionDto = await _electionService.GetByIdDtoAsync(id);
            if (electionDto == null)
            {
                return NotFound();
            }

            
            var viewModel = _mapper.Map<ElectionViewModel>(electionDto);
            return View(viewModel);
        }

        
        public async Task<IActionResult> Create()
        {
            
            var canCreateResult = await _electionService.CanCreateElectionAsync();
            if (!canCreateResult.CanCreate)
            {
                TempData["ErrorMessage"] = canCreateResult.Message;
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new CreateElectionViewModel();
            return View(viewModel);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateElectionViewModel viewModel)
        {
           
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Where(m => !string.IsNullOrEmpty(m)).ToList();
                if (errors.Any())
                {
                    TempData["ErrorMessage"] = string.Join(" | ", errors);
                }
                return View(viewModel);
            }

            var canCreateResult = await _electionService.CanCreateElectionAsync();
            if (!canCreateResult.CanCreate)
            {
                TempData["ErrorMessage"] = canCreateResult.Message;
                return RedirectToAction(nameof(Index));
            }

            var createDto = _mapper.Map<CreateElectionDto>(viewModel);

            var (success, message, electionDto) = await _electionService.CreateElectionDtoAsync(createDto);

            if (success)
            {
                TempData["SuccessMessage"] = "Elección creada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            
            TempData["ErrorMessage"] = message ?? "Error al crear la elección";
            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int id)
        {
           
            if (!await _electionService.CanEditElectionAsync(id))
            {
                TempData["ErrorMessage"] = "Esta elección no puede ser editada en su estado actual";
                return RedirectToAction(nameof(Index));
            }

            
            var electionDto = await _electionService.GetByIdDtoAsync(id);
            if (electionDto == null)
            {
                return NotFound();
            }

            
            var viewModel = _mapper.Map<EditElectionViewModel>(electionDto);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditElectionViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
               
                if (!await _electionService.CanEditElectionAsync(id))
                {
                    TempData["ErrorMessage"] = "Esta elección no puede ser editada en su estado actual";
                    return RedirectToAction(nameof(Index));
                }

               
                var updateDto = _mapper.Map<UpdateElectionDto>(viewModel);
                
                
                var (success, message) = await _electionService.UpdateElectionDtoAsync(updateDto);

                if (success)
                {
                    TempData["SuccessMessage"] = message;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", message);
            }

            return View(viewModel);
        }

        
        public async Task<IActionResult> ManagePositions(int id)
        {
            
            if (!await _electionService.CanManageElectionPositionsAsync(id))
            {
                TempData["ErrorMessage"] = "No se pueden gestionar los puestos de esta elección en su estado actual";
                return RedirectToAction(nameof(Index));
            }

            var electionDto = await _electionService.GetByIdDtoAsync(id);
            if (electionDto == null)
            {
                return NotFound();
            }

            
            var assignedPositions = await _electionPositionService.GetPositionsByElectionAsync(id);

          
            var allActivePositionDtos = await _electivePositionService.GetActivePositionsDtosAsync();
            var unassignedPositions = allActivePositionDtos.Where(p =>
                !assignedPositions.Any(ep => ep.PositionId == p.Id)).ToList();

            var viewModel = new ElectionPositionsViewModel
            {
                ElectionId = electionDto.Id,
                ElectionName = electionDto.Name,
                ElectionDate = electionDto.Date,
                Positions = new List<ElectionPositionsViewModel.PositionItem>(),
                AvailablePositions = new List<ElectionPositionsViewModel.PositionItem>()
            };

            
            foreach (var position in assignedPositions)
            {
                var electivePositionDto = await _electivePositionService.GetByIdDtoAsync(position.PositionId);
                if (electivePositionDto != null)
                {
                    var totalCandidates = await _electionPositionService.GetTotalCandidatesForPositionAsync(position.Id);

                    viewModel.Positions.Add(new ElectionPositionsViewModel.PositionItem
                    {
                        Id = electivePositionDto.Id,
                        Name = electivePositionDto.Name,
                        Description = electivePositionDto.Description,
                        IsAssigned = true,
                        ElectionPositionId = position.Id,
                        TotalCandidates = totalCandidates
                    });
                }
            }

            
            foreach (var position in unassignedPositions)
            {
                viewModel.AvailablePositions.Add(new ElectionPositionsViewModel.PositionItem
                {
                    Id = position.Id,
                    Name = position.Name,
                    Description = position.Description,
                    IsAssigned = false
                });
            }

            return View(viewModel);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPosition(int electionId, int positionId)
        {
           
            if (!await _electionService.CanManageElectionPositionsAsync(electionId))
            {
                TempData["ErrorMessage"] = "No se pueden gestionar los puestos de esta elección en su estado actual";
                return RedirectToAction(nameof(ManagePositions), new { id = electionId });
            }

            var (success, message) = await _electionPositionService.AddPositionToElectionAsync(electionId, positionId);

            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(ManagePositions), new { id = electionId });
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePosition(int electionPositionId, int electionId)
        {
             if (!await _electionService.CanManageElectionPositionsAsync(electionId))
            {
                TempData["ErrorMessage"] = "No se pueden gestionar los puestos de esta elección en su estado actual";
                return RedirectToAction(nameof(ManagePositions), new { id = electionId });
            }

            var (success, message) = await _electionPositionService.RemovePositionFromElectionAsync(electionPositionId);

            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(ManagePositions), new { id = electionId });
        }

       
        public async Task<IActionResult> Start(int id)
        {
            if (!await _electionService.CanStartElectionAsync(id))
            {
                TempData["ErrorMessage"] = "Esta elección no puede ser iniciada en su estado actual";
                return RedirectToAction(nameof(Index));
            }

            var electionDto = await _electionService.GetByIdDtoAsync(id);
            if (electionDto == null)
            {
                return NotFound();
            }

            var viewModel = new ElectionActionViewModel
            {
                Id = electionDto.Id,
                Name = electionDto.Name ?? "",
                Description = electionDto.Description ?? "",
                Date = electionDto.Date,
                TotalPositions = electionDto.TotalPositions
            };

            _logger.LogDebug("Start GET: ElectionId={Id}, Name={Name}, Date={Date}, Positions={Positions}", 
                viewModel.Id, viewModel.Name, viewModel.Date, viewModel.TotalPositions);

            return View(viewModel);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartConfirmed(ElectionActionViewModel viewModel)
        {
            if (viewModel == null || viewModel.Id == 0)
            {
                return BadRequest();
            }

           
            if (string.IsNullOrEmpty(viewModel.Description))
            {
                viewModel.Description = "";
            }

            if (!ModelState.IsValid)
            {
                var electionDto = await _electionService.GetByIdDtoAsync(viewModel.Id);
                if (electionDto != null)
                {
                    viewModel.Name = electionDto.Name;
                    viewModel.Description = electionDto.Description ?? "";
                    viewModel.Date = electionDto.Date;
                    viewModel.TotalPositions = electionDto.TotalPositions;
                }

                return View("Start", viewModel);
            }

            var actionDto = _mapper.Map<ElectionActionDto>(viewModel);

            var (success, message) = await _electionService.StartElectionDtoAsync(actionDto);

            if (success)
            {
                TempData["SuccessMessage"] = message ?? "Elección iniciada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = message ?? "Error al iniciar la elección";
            return View("Start", viewModel);
        }

        
        public async Task<IActionResult> Complete(int id)
        {
            
            if (!await _electionService.CanCompleteElectionAsync(id))
            {
                TempData["ErrorMessage"] = "Esta elección no puede ser completada en su estado actual";
                return RedirectToAction(nameof(Index));
            }

          
            var electionDto = await _electionService.GetByIdDtoAsync(id);
            if (electionDto == null)
            {
                return NotFound();
            }

            
            var viewModel = _mapper.Map<ElectionActionViewModel>(electionDto);
            
           
            ViewBag.TotalVotes = electionDto.TotalVotes;
            ViewBag.TotalVoters = electionDto.TotalVoters;

            return View(viewModel);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteConfirmed(eVote360.Application.ViewModels.Election.ElectionActionViewModel viewModel)
        {
          
            if (viewModel == null || viewModel.Id == 0)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
               
                var electionDto = await _electionService.GetByIdDtoAsync(viewModel.Id);
                if (electionDto != null)
                {
                    ViewBag.TotalVotes = electionDto.TotalVotes;
                    ViewBag.TotalVoters = electionDto.TotalVoters;
                }

                return View("Complete", viewModel);
            }

        
            var actionDto = _mapper.Map<eVote360.Application.Dtos.Election.ElectionActionDto>(viewModel);
            var (success, message) = await _electionService.CompleteElectionDtoAsync(actionDto);

            if (success)
            {
                TempData["SuccessMessage"] = message ?? "Elección finalizada exitosamente";
            }
            else
            {
                TempData["ErrorMessage"] = message ?? "Error al finalizar la elección";
            }

            return RedirectToAction(nameof(Index));
        }

      
        public async Task<IActionResult> Cancel(int id)
        {
            
            if (!await _electionService.CanCancelElectionAsync(id))
            {
                TempData["ErrorMessage"] = "Esta elección no puede ser cancelada en su estado actual";
                return RedirectToAction(nameof(Index));
            }

           
            var electionDto = await _electionService.GetByIdDtoAsync(id);
            if (electionDto == null)
            {
                return NotFound();
            }

            
            var viewModel = _mapper.Map<ElectionActionViewModel>(electionDto);
            return View(viewModel);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(int id, ElectionActionViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                
                var actionDto = _mapper.Map<ElectionActionDto>(viewModel);
                
               
                var (success, message) = await _electionService.CancelElectionDtoAsync(actionDto);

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

            return View("Cancel", viewModel);
        }

       
        public async Task<IActionResult> Results(int id)
        {
           
            var electionDto = await _electionService.GetByIdDtoAsync(id);
            if (electionDto == null)
            {
                return NotFound();
            }

          
            var viewModel = _mapper.Map<ElectionViewModel>(electionDto);

            var positions = await _electionPositionService.GetPositionsByElectionAsync(id);

           
            ViewBag.PositionResults = new Dictionary<int, object>();
            foreach (var position in positions)
            {
              
                var results = await _electionService.GetResultsForPositionDtoAsync(id, position.PositionId);
                ViewBag.PositionResults[position.PositionId] = results;
            }

            return View(viewModel);
        }
    }
}
