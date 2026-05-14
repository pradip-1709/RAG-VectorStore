using HRPolicyAgent.Api.Models;
using HRPolicyAgent.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRPolicyAgent.Api.Controllers;

public class HomeController : Controller
{
    private readonly IHrAgentService _hrAgentService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IHrAgentService hrAgentService, ILogger<HomeController> logger)
    {
        _hrAgentService = hrAgentService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index() => View(new AskViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AskViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        _logger.LogInformation("UI question received: {Question}", model.Question);

        model.Answer = await _hrAgentService.AskAsync(model.Question);
        model.GeneratedAt = DateTime.UtcNow;

        return View(model);
    }
}
