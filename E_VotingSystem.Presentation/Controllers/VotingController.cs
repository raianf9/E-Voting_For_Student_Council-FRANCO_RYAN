using Microsoft.AspNetCore.Mvc;
using E_VotingSystem.Service.Interfaces;

namespace E_VotingSystem.Presentation.Controllers
{
    public class VotingController : Controller
    {
        private readonly ICandidateService _candidateService;
        private readonly IVoteService _voteService;

        public VotingController(ICandidateService candidateService, IVoteService voteService)
        {
            _candidateService = candidateService;
            _voteService = voteService;
        }

        public async Task<IActionResult> Index()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login"); // redirect to login instead of Home
            }

            var candidates = await _candidateService.GetAllAsync();
            return View(candidates);
        }

        [HttpPost]
        public async Task<IActionResult> CastVote(int candidateId)
        {
            var voterId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (voterId == 0)
            {
                TempData["Error"] = "You must log in to vote.";
                return RedirectToAction("Index");
            }

            var success = await _voteService.CastVoteAsync(voterId, candidateId);
            TempData["Message"] = success ? "Vote cast successfully!" : "You have already voted for this position.";
            return RedirectToAction("Index");
        }
    }
}
