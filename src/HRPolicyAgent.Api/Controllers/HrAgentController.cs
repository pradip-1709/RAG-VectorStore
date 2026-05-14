using HRPolicyAgent.Api.Models;
using HRPolicyAgent.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HRPolicyAgent.Api.Controllers;

/// <summary>
/// Exposes the HR Policy Agent over HTTP.
/// </summary>
[ApiController]
[Route("api/hr")]
public class HrAgentController : ControllerBase
{
    private readonly IHrAgentService _hrAgentService;
    private readonly ILogger<HrAgentController> _logger;

    public HrAgentController(
        IHrAgentService hrAgentService,
        ILogger<HrAgentController> logger)
    {
        _hrAgentService = hrAgentService;
        _logger = logger;
    }

    /// <summary>
    /// Ask a question about HR policies.
    /// The agent retrieves relevant policy chunks and returns a grounded answer.
    /// </summary>
    /// <param name="request">The employee's question.</param>
    /// <returns>A grounded answer sourced from HR policy documents.</returns>
    [HttpPost("ask")]
    [ProducesResponseType(typeof(AskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AskAsync([FromBody] AskRequest request)
    {
        // Validate the incoming question
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest(new { error = "Question cannot be empty." });

        _logger.LogInformation("Received HR question: {Question}", request.Question);

        // Delegate to the HR Agent service (RAG pipeline)
        var answer = await _hrAgentService.AskAsync(request.Question);

        return Ok(new AskResponse
        {
            Question = request.Question,
            Answer = answer,
            GeneratedAt = DateTime.UtcNow
        });
    }
}
