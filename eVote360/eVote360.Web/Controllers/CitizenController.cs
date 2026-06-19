using AutoMapper;
using eVote360.Application.Dtos.Citizen;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.Citizen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CitizenController : Controller
    {
        private readonly ICitizenService _citizenService;
        private readonly IMapper _mapper;

        public CitizenController(
            ICitizenService citizenService,
            IMapper mapper)
        {
            _citizenService = citizenService;
            _mapper = mapper;
        }

       
        public async Task<IActionResult> Index()
        {
            var citizens = await _citizenService.GetAllAsync();
            
            
            var citizenDtos = _mapper.Map<IEnumerable<CitizenDto>>(citizens);
            
           
            var viewModels = _mapper.Map<IEnumerable<CitizenViewModel>>(citizenDtos);
            
            return View(viewModels);
        }

       
        public async Task<IActionResult> Create()
        {
            
            if (!await _citizenService.CanModifyCitizensAsync())
            {
                TempData["ErrorMessage"] = "No se pueden crear ciudadanos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            return View(new CreateCitizenViewModel());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCitizenViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
               
                var createDto = _mapper.Map<CreateCitizenDto>(viewModel);
                
                
                var citizen = _mapper.Map<Domain.Entities.Citizen>(createDto);
                
                
                citizen.Id = 0;
                citizen.ActiveState = true;
                
                var (success, message, createdCitizen) = await _citizenService.CreateCitizenAsync(citizen);
                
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
            
            if (!await _citizenService.CanModifyCitizensAsync())
            {
                TempData["ErrorMessage"] = "No se pueden editar ciudadanos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var citizen = await _citizenService.GetByIdAsync(id);
            if (citizen == null)
            {
                return NotFound();
            }
            
            
            var citizenDto = _mapper.Map<UpdateCitizenDto>(citizen);
            
            
            var viewModel = _mapper.Map<EditCitizenViewModel>(citizenDto);
            
            return View(viewModel);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditCitizenViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
               
                var updateDto = _mapper.Map<UpdateCitizenDto>(viewModel);
                
               
                var citizen = _mapper.Map<Domain.Entities.Citizen>(updateDto);

                var (success, message) = await _citizenService.UpdateCitizenAsync(citizen);
                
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
            
            if (!await _citizenService.CanModifyCitizensAsync())
            {
                TempData["ErrorMessage"] = "No se pueden modificar ciudadanos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var citizen = await _citizenService.GetByIdAsync(id);
            if (citizen == null)
            {
                return NotFound();
            }

            
            var citizenDto = _mapper.Map<CitizenDto>(citizen);
            
            
            var viewModel = _mapper.Map<CitizenViewModel>(citizenDto);

            ViewBag.IsActivating = !citizen.ActiveState;
            
            return View(viewModel);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool activeState)
        {
            var (success, message) = await _citizenService.SetCitizenStatusAsync(id, activeState);
            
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
