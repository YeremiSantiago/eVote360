using AutoMapper;
using eVote360.Application.Dtos.Vote;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.Voting;
using eVote360.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Tesseract;

namespace eVote360.Web.Controllers
{
    public class VotingController : Controller
    {
        private readonly ICitizenService _citizenService;
        private readonly IElectionService _electionService;
        private readonly IVoteService _voteService;
        private readonly IElectivePositionService _electivePositionService;
        private readonly IElectionPositionService _electionPositionService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService; 

        public VotingController(
            ICitizenService citizenService,
            IElectionService electionService,
            IVoteService voteService,
            IElectionPositionService electionPositionService,
            IWebHostEnvironment webHostEnvironment,
            IElectivePositionService electivePositionService,
            IMapper mapper,
            IEmailService emailService) 
        {
            _citizenService = citizenService;
            _electionService = electionService;
            _voteService = voteService;
            _electionPositionService = electionPositionService;
            _webHostEnvironment = webHostEnvironment;
            _electivePositionService = electivePositionService;
            _mapper = mapper;
            _emailService = emailService;
        }

       
        public IActionResult IdentityValidation()
        {
            try
            {
             
                var citizenId = HttpContext.Session.GetInt32("CitizenId");
                var electionId = HttpContext.Session.GetInt32("ElectionId");
                var idCardNumber = HttpContext.Session.GetString("IdCardNumber");
                
               
                if (citizenId == null && TempData["CitizenId"] != null)
                {
                    citizenId = (int)TempData["CitizenId"];
                }
                
                if (electionId == null && TempData["ElectionId"] != null)
                {
                    electionId = (int)TempData["ElectionId"];
                }
                
                if (idCardNumber == null && TempData["IdCardNumber"] != null)
                {
                    idCardNumber = (string)TempData["IdCardNumber"];
                }
                
                
                if (citizenId == null || electionId == null || idCardNumber == null)
                {
                    
                    var debugInfo = "Datos faltantes: ";
                    if (citizenId == null) debugInfo += "CitizenId ";
                    if (electionId == null) debugInfo += "ElectionId ";
                    if (idCardNumber == null) debugInfo += "IdCardNumber ";
                    
                    TempData["ErrorMessage"] = $"No se pudieron recuperar los datos necesarios. Por favor, inténtelo de nuevo. ({debugInfo})";
                    return RedirectToAction("Index", "Home");
                }
                
                var model = new IdentityValidationViewModel
                {
                    CitizenId = citizenId.Value,
                    ElectionId = electionId.Value,
                    IdCardNumber = idCardNumber
                };
                
              
                TempData.Keep("CitizenId");
                TempData.Keep("ElectionId");
                TempData.Keep("IdCardNumber");
                
                
                HttpContext.Session.SetInt32("CitizenId", citizenId.Value);
                HttpContext.Session.SetInt32("ElectionId", electionId.Value);
                HttpContext.Session.SetString("IdCardNumber", idCardNumber);
                
                return View(model);
            }
            catch (Exception ex)
            {
              
                System.Diagnostics.Debug.WriteLine($"ERROR en IdentityValidation: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                
                TempData["ErrorMessage"] = $"Ha ocurrido un error al procesar su solicitud: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IdentityValidation(IdentityValidationViewModel model)
        {
            if (TempData["CitizenId"] == null || TempData["ElectionId"] == null || TempData["IdCardNumber"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            model.CitizenId = (int)TempData["CitizenId"];
            model.ElectionId = (int)TempData["ElectionId"];
            model.IdCardNumber = (string)TempData["IdCardNumber"];

            if (!ModelState.IsValid)
            {
                TempData.Keep("CitizenId");
                TempData.Keep("ElectionId");
                TempData.Keep("IdCardNumber");
                return View(model);
            }

            if (model.IdCardImage == null || model.IdCardImage.Length == 0)
            {
                ModelState.AddModelError("IdCardImage", "Debe proporcionar una imagen de su cédula.");
                TempData.Keep("CitizenId");
                TempData.Keep("ElectionId");
                TempData.Keep("IdCardNumber");
                return View(model);
            }

           
            var fileName = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()) + Path.GetExtension(model.IdCardImage.FileName);
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "temp", fileName);

           
            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.IdCardImage.CopyToAsync(stream);
            }

            try
            {
                
                var extractedText = await ProcessOcrAsync(filePath);

                
                if (extractedText.Contains(model.IdCardNumber))
                {
                     TempData["CitizenId"] = model.CitizenId;
                    TempData["ElectionId"] = model.ElectionId;

                    
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }

                    return RedirectToAction("Positions");
                }
                else
                {
                    ModelState.AddModelError("IdCardImage", "Los datos extraídos de la foto no coinciden con los datos previamente ingresados.");
                    TempData.Keep("CitizenId");
                    TempData.Keep("ElectionId");
                    TempData.Keep("IdCardNumber");

                   
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }

                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("IdCardImage", $"Error al procesar la imagen: {ex.Message}");
                TempData.Keep("CitizenId");
                TempData.Keep("ElectionId");
                TempData.Keep("IdCardNumber");

                
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                return View(model);
            }
        }

      
        public async Task<IActionResult> Positions()
        {
            if (TempData["CitizenId"] == null || TempData["ElectionId"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var citizenId = (int)TempData["CitizenId"];
            var electionId = (int)TempData["ElectionId"];

            
            var availablePositionDtos = await _voteService.GetAvailablePositionsForVotingDtoAsync(citizenId);

            if (!availablePositionDtos.Any())
            {
                TempData["SuccessMessage"] = "Ha completado su proceso de votación en todos los puestos disponibles.";
                return RedirectToAction("VotingComplete");
            }

          
            var positions = _mapper.Map<List<PositionViewModel>>(availablePositionDtos);

            var model = new PositionsViewModel
            {
                CitizenId = citizenId,
                ElectionId = electionId,
                Positions = positions
            };

            
            TempData.Keep("CitizenId");
            TempData.Keep("ElectionId");

            return View(model);
        }

       
        public async Task<IActionResult> Candidates(int id)
        {
            if (TempData["CitizenId"] == null || TempData["ElectionId"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var citizenId = (int)TempData["CitizenId"];
            var electionId = (int)TempData["ElectionId"];

            
            if (await _voteService.HasCitizenVotedForPositionAsync(citizenId, electionId, id))
            {
                TempData["ErrorMessage"] = "Ya ha ejercido su derecho al voto para este puesto.";
                return RedirectToAction("Positions");
            }

           
            var candidateDtos = await _voteService.GetCandidatesForPositionDtoAsync(id);

            
            var candidates = _mapper.Map<List<CandidateSelectionViewModel>>(candidateDtos);

            var model = new CandidatesViewModel
            {
                CitizenId = citizenId,
                ElectionId = electionId,
                ElectionPositionId = id,
                Candidates = candidates,
                VoteNone = false
            };

           
            TempData.Keep("CitizenId");
            TempData.Keep("ElectionId");

            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote(CandidatesViewModel model)
        {
            if (TempData["CitizenId"] == null || TempData["ElectionId"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                TempData.Keep("CitizenId");
                TempData.Keep("ElectionId");
                return RedirectToAction("Candidates", new { id = model.ElectionPositionId });
            }

            
            if (!model.SelectedCandidateId.HasValue && !model.VoteNone)
            {
                TempData["ErrorMessage"] = "Debe seleccionar un candidato o la opción 'Ninguno'.";
                TempData.Keep("CitizenId");
                TempData.Keep("ElectionId");
                return RedirectToAction("Candidates", new { id = model.ElectionPositionId });
            }

          
            var createVoteDto = new CreateVoteDto
            {
                CitizenId = model.CitizenId,
                ElectionId = model.ElectionId,
                ElectionPositionId = model.ElectionPositionId,
                ElectionCandidateId = model.SelectedCandidateId,
                VoteNone = model.VoteNone
            };

            
            var (success, message) = await _voteService.RegisterVoteDtoAsync(createVoteDto);

            if (!success)
            {
                TempData["ErrorMessage"] = message;
                TempData.Keep("CitizenId");
                TempData.Keep("ElectionId");
                return RedirectToAction("Candidates", new { id = model.ElectionPositionId });
            }

            TempData["SuccessMessage"] = "Su voto ha sido registrado exitosamente.";
            TempData.Keep("CitizenId");
            TempData.Keep("ElectionId");

            return RedirectToAction("Positions");
        }

      
        public async Task<IActionResult> VotingComplete()
        {
            var citizenId = TempData["CitizenId"] as int?;
            if (citizenId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var citizen = await _citizenService.GetByIdDtoAsync(citizenId.Value);
            if (citizen != null && !string.IsNullOrEmpty(citizen.Email))
            {
                try
                {
                    var electionId = (int)TempData["ElectionId"];
                    
                    var electionDto = await _electionService.GetByIdDtoAsync(electionId);
                    var voteSummary = await _voteService.GetVoteSummaryForCitizenDtoAsync(citizenId.Value, electionId);
                    
                    // Usar el nuevo método específico del EmailService
                    var emailSent = await _emailService.SendVotingSummaryAsync(
                        citizen.Email, 
                        citizen.FirstName, 
                        electionDto?.Name ?? "Elección actual", 
                        voteSummary.VoteItems.ToList());
                    
                    ViewBag.EmailSent = emailSent;
                }
                catch (Exception ex)
                {
                    // Log del error específico
                    System.Diagnostics.Debug.WriteLine($"Error al enviar correo: {ex.Message}");
                    ViewBag.EmailSent = false;
                }
            }
            else
            {
                ViewBag.EmailSent = false;
            }

            return View();
        }

        private async Task<string> ProcessOcrAsync(string imagePath)
        {
            return await Task.Run(() =>
            {
                try
                {
                    var tessdataPath = Path.Combine(_webHostEnvironment.ContentRootPath, "tessdata");
                    
                    if (!Directory.Exists(tessdataPath))
                    {
                        throw new DirectoryNotFoundException($"El directorio tessdata no existe: {tessdataPath}");
                    }
                    
                    var dataFiles = Directory.GetFiles(tessdataPath, "*.traineddata");
                    if (dataFiles.Length == 0)
                    {
                        throw new FileNotFoundException($"No se encontraron archivos de datos de Tesseract en: {tessdataPath}");
                    }
                    
                    if (!System.IO.File.Exists(imagePath))
                    {
                        throw new FileNotFoundException($"El archivo de imagen no existe: {imagePath}");
                    }

                    using (var engine = new TesseractEngine(tessdataPath, "spa", EngineMode.Default))
                    {
                        using (var img = Pix.LoadFromFile(imagePath))
                        {
                            using (var page = engine.Process(img))
                            {
                                var text = page.GetText();
                                return text;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error en OCR: {ex.Message}. Detalles: {ex.StackTrace}", ex);
                }
            });
        }

        public IActionResult TestRedirect()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TestRedirectPost(string testField)
        {
            TempData["SuccessMessage"] = "La redirección funcionó correctamente: " + testField;
            return RedirectToAction("Positions");
        }
    }
}
