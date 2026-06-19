using AutoMapper;
using eVote360.Application.Dtos.LeaderPartyAssignment;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.LeaderParty;
using eVote360.Domain.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LeaderPartyAssignmentController : Controller
    {
        private readonly ILeaderPartyAssignmentService _leaderPartyAssignmentService;
        private readonly IUserService _userService;
        private readonly IPoliticalPartyService _politicalPartyService;
        private readonly IMapper _mapper;

        public LeaderPartyAssignmentController(
            ILeaderPartyAssignmentService leaderPartyAssignmentService,
            IUserService userService,
            IPoliticalPartyService politicalPartyService,
            IMapper mapper)
        {
            _leaderPartyAssignmentService = leaderPartyAssignmentService;
            _userService = userService;
            _politicalPartyService = politicalPartyService;
            _mapper = mapper;
        }

        
        public async Task<IActionResult> Index()
        {
            
            var assignmentDtos = await _leaderPartyAssignmentService.GetLeaderAssignmentsDtosAsync();
            
           
            var viewModels = _mapper.Map<IEnumerable<LeaderPartyAssignmentViewModel>>(assignmentDtos);
            
            return View(viewModels);
        }

        
        public async Task<IActionResult> Create()
        {
            
            if (!await _leaderPartyAssignmentService.CanModifyAssignmentsAsync())
            {
                TempData["ErrorMessage"] = "No se pueden crear asignaciones mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = await PrepareCreateViewModelAsync();
            return View(viewModel);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateLeaderPartyAssignmentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
               
                if (await _leaderPartyAssignmentService.IsUserAssignedToAnyPartyAsync(viewModel.UserId))
                {
                    ModelState.AddModelError("UserId", "Este dirigente ya está relacionado con otro partido político");
                    viewModel = await PrepareCreateViewModelAsync();
                    return View(viewModel);
                }

                
                var createDto = new CreateLeaderPartyAssignmentDto
                {
                    UserId = viewModel.UserId,
                    PartyId = viewModel.PartyId
                };
                
               
                var (success, message, _) = await _leaderPartyAssignmentService.CreateAssignmentDtoAsync(createDto);

                if (success)
                {
                    TempData["SuccessMessage"] = "Asignación creada exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", message);
                viewModel = await PrepareCreateViewModelAsync();
            }

            return View(viewModel);
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            
            if (!await _leaderPartyAssignmentService.CanModifyAssignmentsAsync())
            {
                TempData["ErrorMessage"] = "No se pueden eliminar asignaciones mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            
            var assignmentDto = await _leaderPartyAssignmentService.GetByIdDtoAsync(id);
            if (assignmentDto == null)
            {
                return NotFound();
            }

           
            var viewModel = _mapper.Map<LeaderPartyAssignmentViewModel>(assignmentDto);

            return View(viewModel);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, message) = await _leaderPartyAssignmentService.RemoveAssignmentAsync(id);

            if (success)
            {
                TempData["SuccessMessage"] = "Asignación eliminada exitosamente";
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Index));
        }

        
        private async Task<CreateLeaderPartyAssignmentViewModel> PrepareCreateViewModelAsync()
        {
            var politicalLeaderDtos = await _userService.GetUsersByRoleDtoAsync(Role.PoliticalLeader);

            
            var availableLeaders = new List<CreateLeaderPartyAssignmentViewModel.UserDropdownItem>();
            foreach (var leader in politicalLeaderDtos)
            {
                if (leader.ActiveState && !await _leaderPartyAssignmentService.IsUserAssignedToAnyPartyAsync(leader.Id))
                {
                    availableLeaders.Add(new CreateLeaderPartyAssignmentViewModel.UserDropdownItem
                    {
                        Id = leader.Id,
                        FullName = $"{leader.FirstName} {leader.LastName}"
                    });
                }
            }

           
            var activePartyDtos = await _politicalPartyService.GetActivePartiesDtosAsync();
            var availableParties = activePartyDtos.Select(p => new CreateLeaderPartyAssignmentViewModel.PartyDropdownItem
            {
                Id = p.Id,
                Name = p.Name,
                Acronym = p.Acronym
            }).ToList();

            return new CreateLeaderPartyAssignmentViewModel
            {
                AvailableUsers = availableLeaders,
                AvailableParties = availableParties
            };
        }
    }
}
