using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.Account;
using eVote360.Application.Dtos.User; 
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using eVote360.Domain.Common.Enums;

namespace eVote360.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly ILeaderPartyAssignmentService _leaderPartyAssignmentService;

        public AccountController(
            IUserService userService,
            ILeaderPartyAssignmentService leaderPartyAssignmentService)
        {
            _userService = userService;
            _leaderPartyAssignmentService = leaderPartyAssignmentService;
        }

        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole(Role.Admin.ToString()))
                {
                    return RedirectToAction("Admin", "Home");
                }
                else if (User.IsInRole(Role.PoliticalLeader.ToString()))
                {
                    return RedirectToAction("Index", "Leader");
                }
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            
            var (isValid, message, user) = await _userService.AuthenticateAsync(model.Username, model.Password);

            if (!isValid || user == null)
            {
               
                ModelState.AddModelError("", message);
                return View(model);
            }

           
            var userDto = new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role,
                ActiveState = user.ActiveState
            };

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userDto.Id.ToString()),
                new Claim(ClaimTypes.Name, userDto.UserName), 
                new Claim(ClaimTypes.GivenName, $"{userDto.FirstName} {userDto.LastName}"),
                new Claim(ClaimTypes.Email, userDto.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, userDto.Role.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(3) 
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties);

            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
            {
                if (userDto.Role == Role.Admin)
                {
                    return RedirectToAction("Admin", "Home");
                }
                else if (userDto.Role == Role.PoliticalLeader)
                {
                    return RedirectToAction("Index", "Leader");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            return Redirect(returnUrl);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
