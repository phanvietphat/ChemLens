using System.Security.Claims;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/surveys")]
public sealed class SurveysController : ControllerBase
{
    private readonly SurveyService _surveyService;

    public SurveysController(SurveyService surveyService) =>
        _surveyService = surveyService;

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SurveyRequest request,
        CancellationToken cancellationToken)
    {
        var survey = await _surveyService.SubmitAsync(request, GetUserId(), cancellationToken);
        return Ok(ApiResponse.Ok(survey));
    }

    private long? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return long.TryParse(value, out var userId) ? userId : null;
    }
}
