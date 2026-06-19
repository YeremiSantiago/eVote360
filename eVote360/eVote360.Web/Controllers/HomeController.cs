using eVote360.Application.Interfaces;
using eVote360.Application.ViewModels.Voting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using eVote360.Application.ViewModels.Election;
using eVote360.Domain.Common.Enums;
using System.Linq;
using System.Threading.Tasks;

namespace eVote360.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICitizenService _citizenService;
        private readonly IElectionService _electionService;
        private readonly IVoteService _voteService;

        public HomeController(
            ICitizenService citizenService,
            IElectionService electionService,
            IVoteService voteService)
        {
            _citizenService = citizenService;
            _electionService = electionService;
            _voteService = voteService;
        }

        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Admin", "Home");
                }
                else if (User.IsInRole("PoliticalLeader"))
                {
                    return RedirectToAction("Index", "Leader");
                }
            }

            return View(new IdCardViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValidateIdCard(IdCardViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View("Index", model);

              
                var (canVote, message) = await _citizenService.CanCitizenVoteAsync(model.IdCardNumber);
                if (!canVote)
                {
                    
                    ModelState.AddModelError("IdCardNumber", message);
                    return View("Index", model);
                }

               
                var citizen = await _citizenService.GetCitizenByIdCardAsync(model.IdCardNumber);
                var activeElection = await _electionService.GetActiveElectionAsync();

                TempData["CitizenId"] = citizen.Id;
                TempData["ElectionId"] = activeElection.Id;
                TempData["IdCardNumber"] = model.IdCardNumber;

                HttpContext.Session.SetInt32("CitizenId", citizen.Id);
                HttpContext.Session.SetInt32("ElectionId", activeElection.Id);
                HttpContext.Session.SetString("IdCardNumber", model.IdCardNumber);

                return RedirectToAction("IdentityValidation", "Voting");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ValidateIdCard: {ex.Message}");
                ModelState.AddModelError("", "Ha ocurrido un error al procesar su solicitud.");
                return View("Index", model);
            }
        }

        public IActionResult AccessDenied(string message = null)
        {
            ViewBag.Message = message ?? "No tiene permisos para acceder a esta sección.";
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin(int? selectedYear = null)
        {
            var viewModel = new ElectionYearSummaryViewModel();

            viewModel.AvailableYears = await _electionService.GetElectionYearsAsync();

            if (!viewModel.AvailableYears.Any())
            {
                return View(viewModel);
            }

            viewModel.SelectedYear = selectedYear ?? viewModel.AvailableYears.First();

            var elections = await _electionService.GetElectionsByYearAsync(viewModel.SelectedYear);

            foreach (var election in elections)
            {
                var stats = await _electionService.GetElectionStatisticsAsync(election.Id);

                viewModel.Elections.Add(new ElectionSummaryItemViewModel
                {
                    Id = election.Id,
                    Name = election.Name,
                    Date = election.Date,
                    TotalParties = stats.TotalParties,
                    TotalCandidates = stats.TotalCandidates,
                    TotalVotes = stats.TotalVotes,
                    State = election.StateElection.ToString(),
                    IsActive = election.StateElection == StateElection.Inprogress
                });
            }

            return View(viewModel);
        }
    }
}
