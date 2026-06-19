using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using eVote360.Application.Dtos.User;
using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eVote360.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UserController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

      
        public async Task<IActionResult> Index()
        {
            var userDtos = await _userService.GetAllDtosAsync();
            var viewModels = _mapper.Map<IEnumerable<UserViewModel>>(userDtos);
            
           
            ViewBag.HasActiveElection = !await _userService.CanModifyUsersAsync();
            
            return View(viewModels);
        }

        
        public async Task<IActionResult> Create()
        {
            
            if (!await _userService.CanModifyUsersAsync())
            {
                TempData["ErrorMessage"] = "No se pueden crear usuarios mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            return View(new CreateUserViewModel());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
               
                if (await _userService.UsernameExistsAsync(viewModel.UserName))
                {
                    ModelState.AddModelError("UserName", $"Ya existe un usuario con el nombre '{viewModel.UserName}'");
                    return View(viewModel);
                }

              
                var createDto = _mapper.Map<CreateUserDto>(viewModel);

                
                var (success, message, userDto) = await _userService.CreateUserDtoAsync(createDto);

                if (success)
                {
                    TempData["SuccessMessage"] = "Usuario creado exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", message);
            }

            return View(viewModel);
        }

       
        public async Task<IActionResult> Edit(int id)
        {
            
            if (!await _userService.CanModifyUsersAsync())
            {
                TempData["ErrorMessage"] = "No se pueden editar usuarios mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var userDto = await _userService.GetByIdDtoAsync(id);
            if (userDto == null)
            {
                return NotFound();
            }

           
            var viewModel = _mapper.Map<EditUserViewModel>(userDto);
            return View(viewModel);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditUserViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                 if (await _userService.UsernameExistsAsync(viewModel.UserName, viewModel.Id))
                {
                    ModelState.AddModelError("UserName", $"Ya existe otro usuario con el nombre '{viewModel.UserName}'");
                    return View(viewModel);
                }

             
                var updateDto = _mapper.Map<UpdateUserDto>(viewModel);

              
                var (success, message) = await _userService.UpdateUserDtoAsync(updateDto);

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
           
            if (!await _userService.CanModifyUsersAsync())
            {
                TempData["ErrorMessage"] = "No se pueden modificar usuarios mientras hay una elección activa";
                return RedirectToAction(nameof(Index));
            }

            var userDto = await _userService.GetByIdDtoAsync(id);
            if (userDto == null)
            {
                return NotFound();
            }

         
            var viewModel = _mapper.Map<UserViewModel>(userDto);
            ViewBag.IsActivating = !userDto.ActiveState;

            return View(viewModel);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, bool activeState)
        {
            var (success, message) = await _userService.SetUserStatusAsync(id, activeState);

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
