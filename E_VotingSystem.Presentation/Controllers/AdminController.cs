using Microsoft.AspNetCore.Mvc;
using E_VotingSystem.Service.Interfaces;
using E_VotingSystem.Infrastructure.Entities;

namespace E_VotingSystem.Presentation.Controllers
{
    public class AdminController : Controller
    {
        private readonly ICandidateService _candidateService;
        private readonly IVoteService _voteService;

        public AdminController(ICandidateService candidateService, IVoteService voteService)
        {
            _candidateService = candidateService;
            _voteService = voteService;
        }

        public async Task<IActionResult> Index()
        {
            var candidates = await _candidateService.GetAllAsync();
            return View(candidates);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name, string position)
        {
            await _candidateService.CreateAsync(new Candidate { Name = name, Position = position });
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _candidateService.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Results()
        {
            var results = await _voteService.GetResultsAsync();
            return View(results);
        }
    }
}
