using AutoMapper;
using eVote360.Application.Dtos.ElectivePosition;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.ElectivePosition;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ElectivePositionController : Controller
    {
        private readonly IElectivePositionService _electivePositionService;
        private readonly IMapper _mapper;

        public ElectivePositionController(
            IElectivePositionService electivePositionService,
            IMapper mapper)
        {
            _electivePositionService = electivePositionService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var positionDtos = await _electivePositionService.GetAllDtosAsync();
            var viewModels = _mapper.Map<IEnumerable<ElectivePositionViewModel>>(positionDtos);

           
            ViewBag.HasActiveElection = !await _electivePositionService.CanModifyPositionsAsync();

            return View(viewModels);
        }

        public async Task<IActionResult> Create()
        {
           
            if (!await _electivePositionService.CanModifyPositionsAsync())
            {
                TempData["ErrorMessage"] = "No se pueden crear puestos electivos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            return View(new CreateElectivePositionViewModel());
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateElectivePositionViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                
                var createDto = _mapper.Map<CreateElectivePositionDto>(viewModel);
                
                
                var (success, message, positionDto) = await _electivePositionService.CreatePositionDtoAsync(createDto);

                if (success)
                {
                    TempData["SuccessMessage"] = message;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", message);
            }

            return View(viewModel);
        }

        
        public async Task<IActionResult> Edit(int id)
        {
           
            if (!await _electivePositionService.CanModifyPositionsAsync())
            {
                TempData["ErrorMessage"] = "No se pueden editar puestos electivos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var positionDto = await _electivePositionService.GetByIdDtoAsync(id);
            if (positionDto == null)
            {
                return NotFound();
            }

            
            var viewModel = _mapper.Map<EditElectivePositionViewModel>(positionDto);
            return View(viewModel);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditElectivePositionViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                
                var updateDto = _mapper.Map<UpdateElectivePositionDto>(viewModel);
                
                
                var (success, message) = await _electivePositionService.UpdatePositionDtoAsync(updateDto);

                if (success)
                {
                    TempData["SuccessMessage"] = message;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", message);
            }

            return View(viewModel);
        }

        
        public async Task<IActionResult> ChangeStatus(int id)
        {
          
            if (!await _electivePositionService.CanModifyPositionsAsync())
            {
                TempData["ErrorMessage"] = "No se pueden modificar puestos electivos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var positionDto = await _electivePositionService.GetByIdDtoAsync(id);
            if (positionDto == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<ElectivePositionViewModel>(positionDto);
            ViewBag.IsActivating = !positionDto.ActiveState;

            return View(viewModel);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool activeState)
        {
            var (success, message) = await _electivePositionService.SetPositionStatusAsync(id, activeState);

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
    }
}