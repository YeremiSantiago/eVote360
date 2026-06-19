using AutoMapper;
using eVote360.Application.Dtos.PoliticalParty;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.PoliticalParty;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PoliticalPartyController : Controller
    {
        private readonly IPoliticalPartyService _politicalPartyService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IMapper _mapper;
        private readonly ILogger<PoliticalPartyController> _logger;

        public PoliticalPartyController(
            IPoliticalPartyService politicalPartyService,
            IWebHostEnvironment webHostEnvironment,
            IMapper mapper,
            ILogger<PoliticalPartyController> logger)
        {
            _politicalPartyService = politicalPartyService;
            _webHostEnvironment = webHostEnvironment;
            _mapper = mapper;
            _logger = logger;
        }

       
        public async Task<IActionResult> Index()
        {
            var partyDtos = await _politicalPartyService.GetAllDtosAsync();
            var viewModels = _mapper.Map<IEnumerable<PoliticalPartyViewModel>>(partyDtos);
            return View(viewModels);
        }

        
        public async Task<IActionResult> Create()
        {
           
            if (!await _politicalPartyService.CanModifyPartiesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden crear partidos políticos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            return View(new CreatePoliticalPartyViewModel());
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePoliticalPartyViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                
                if (await _politicalPartyService.AcronymExistsAsync(viewModel.Acronym))
                {
                    ModelState.AddModelError("Acronym", $"Ya existe un partido con las siglas '{viewModel.Acronym}'");
                    return View(viewModel);
                }

                string logoUrl = null;
                if (viewModel.Logo != null)
                {
                    
                    logoUrl = await SaveLogoAsync(viewModel.Logo);
                }

               
                var createDto = _mapper.Map<CreatePoliticalPartyDto>(viewModel);
                
                
                var (success, message, partyDto) = await _politicalPartyService.CreatePartyDtoAsync(createDto, logoUrl);

                if (success)
                {
                    TempData["SuccessMessage"] = message;
                    return RedirectToAction(nameof(Index));
                }

               
                if (logoUrl != null)
                {
                    DeleteLogo(logoUrl);
                }

                ModelState.AddModelError("", message);
            }

            return View(viewModel);
        }

        
        public async Task<IActionResult> Edit(int id)
        {
           
            if (!await _politicalPartyService.CanModifyPartiesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden editar partidos políticos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var partyDto = await _politicalPartyService.GetByIdDtoAsync(id);
            if (partyDto == null)
            {
                return NotFound();
            }

            
            var viewModel = _mapper.Map<EditPoliticalPartyViewModel>(partyDto);
            viewModel.ChangeLogo = false; 
            return View(viewModel);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditPoliticalPartyViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
               
                var errors = ModelState
                    .Where(kvp => kvp.Value.Errors.Count > 0)
                    .Select(kvp => new
                    {
                        Field = kvp.Key,
                        Errors = kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    }).ToArray();

                foreach (var e in errors)
                {
                    _logger.LogWarning("ModelState error en campo {Field}: {Errors}", e.Field, string.Join("; ", e.Errors));
                }

                
                var first = errors.SelectMany(x => x.Errors).FirstOrDefault();
                if (!string.IsNullOrEmpty(first))
                {
                    TempData["ErrorMessage"] = first;
                }

                return View(viewModel);
            }

           
            if (await _politicalPartyService.AcronymExistsAsync(viewModel.Acronym, viewModel.Id))
            {
                ModelState.AddModelError("Acronym", $"Ya existe otro partido con las siglas '{viewModel.Acronym}'");
                return View(viewModel);
            }

            string logoUrl = viewModel.CurrentLogoUrl;

            if (viewModel.ChangeLogo && viewModel.NewLogo != null)
            {
                logoUrl = await SaveLogoAsync(viewModel.NewLogo);

                if (!string.IsNullOrEmpty(viewModel.CurrentLogoUrl))
                {
                    DeleteLogo(viewModel.CurrentLogoUrl);
                }
            }

            var updateDto = _mapper.Map<UpdatePoliticalPartyDto>(viewModel);

            var (success, message) = await _politicalPartyService.UpdatePartyDtoAsync(updateDto, logoUrl);

            if (success)
            {
                TempData["SuccessMessage"] = message;
                return RedirectToAction(nameof(Index));
            }

            if (viewModel.ChangeLogo && viewModel.NewLogo != null)
            {
                DeleteLogo(logoUrl);
            }

            ModelState.AddModelError("", message);
            return View(viewModel);
        }

        
        public async Task<IActionResult> ChangeStatus(int id)
        {
            
            if (!await _politicalPartyService.CanModifyPartiesAsync())
            {
                TempData["ErrorMessage"] = "No se pueden modificar partidos políticos mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var partyDto = await _politicalPartyService.GetByIdDtoAsync(id);
            if (partyDto == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<PoliticalPartyViewModel>(partyDto);
            ViewBag.IsActivating = !partyDto.ActiveState;

            return View(viewModel);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool activeState)
        {
            var (success, message) = await _politicalPartyService.SetPartyStatusAsync(id, activeState);

            if (success)
            {
                string action = activeState ? "activado" : "desactivado";
                TempData["SuccessMessage"] = $"Partido político {action} exitosamente";
            }
            else
            {
                TempData["ErrorMessage"] = "Error al cambiar el estado del partido político";
            }

            return RedirectToAction(nameof(Index));
        }

        
        private async Task<string> SaveLogoAsync(IFormFile logoFile)
        {
          
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "parties");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

           
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(logoFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

           using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await logoFile.CopyToAsync(stream);
            }

            
            return Path.Combine("uploads", "parties", uniqueFileName).Replace("\\", "/");
        }

      
        private void DeleteLogo(string logoUrl)
        {
            if (string.IsNullOrEmpty(logoUrl))
                return;

            try
            {
                
                var relativePath = logoUrl.Replace("/", Path.DirectorySeparatorChar.ToString())
                                  .Replace("\\", Path.DirectorySeparatorChar.ToString());
                string filePath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error eliminando logo: {LogoUrl}", logoUrl);
            }
        }
    }
}
