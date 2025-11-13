using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Redirect to VotingController/Index
        return RedirectToAction("Index", "Voting");
    }

    public IActionResult Vote()
    {
        return RedirectToAction("Index", "Voting");
    }

    public IActionResult Results()
    {
        return View(); // keep your results page as is
    }
}
