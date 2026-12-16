using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/analytics")]
public sealed class AnalyticsController : ControllerBase
{
    private readonly AnalyticsService _analyticsService;

    public AnalyticsController(AnalyticsService analyticsService) =>
        _analyticsService = analyticsService;

    [AllowAnonymous]
    [HttpGet("public-overview")]
    public async Task<IActionResult> GetPublicOverview(
        CancellationToken cancellationToken)
    {
        var summary = await _analyticsService.GetPrePostSummaryAsync(
            null,
            null,
            cancellationToken);
        return Ok(ApiResponse.Ok(summary));
    }

    [Authorize(Policy = Permissions.AnalyticsViewSkkn)]
    [HttpGet("skkn-summary")]
    public async Task<IActionResult> GetSkknSummary(
        [FromQuery] long? topicId,
        [FromQuery] long? lessonId,
        [FromQuery] long? batchId,
        [FromQuery] long? provisionedByUserId,
        CancellationToken cancellationToken)
    {
        var summary = await _analyticsService.GetPrePostSummaryAsync(
            topicId,
            lessonId,
            batchId,
            provisionedByUserId,
            cancellationToken);
        return Ok(ApiResponse.Ok(summary));
    }

    [Authorize(Policy = Permissions.AnalyticsExportCsv)]
    [HttpGet("export-csv")]
    public async Task<IActionResult> ExportCsv(
        [FromQuery] string type = "attempts",
        CancellationToken cancellationToken = default)
    {
        var bytes = type.Equals("surveys", StringComparison.OrdinalIgnoreCase)
            ? await _analyticsService.ExportSurveysCsvAsync(cancellationToken)
            : await _analyticsService.ExportAttemptsCsvAsync(cancellationToken);

        return File(bytes, "text/csv; charset=utf-8", $"{type}.csv");
    }
}
