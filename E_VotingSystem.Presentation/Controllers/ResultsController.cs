using Microsoft.AspNetCore.Mvc;
using E_VotingSystem.Service.Interfaces;

namespace E_VotingSystem.Presentation.Controllers
{
    public class ResultsController : Controller
    {
        private readonly IVoteService _voteService;

        public ResultsController(IVoteService voteService)
        {
            _voteService = voteService;
        }

        public async Task<IActionResult> Index()
        {
            // Check if user is logged in and role is Admin
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                // If not Admin, deny access
                return Forbid(); // or RedirectToAction("Index", "Voting") with message
            }

            var results = await _voteService.GetResultsAsync();

            // Group by position
            var groupedResults = results
                .GroupBy(r => r.candidate.Position)
                .ToDictionary(g => g.Key, g => g.Select(r => (r.candidate.Name, r.votes)).ToList());

            return View(groupedResults);
        }
    }
}
