using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/translate")]
public sealed class TranslationController : ControllerBase
{
    private readonly TranslationService _translationService;

    public TranslationController(TranslationService translationService)
    {
        _translationService = translationService;
    }

    [HttpPost("vi-to-en")]
    public async Task<IActionResult> VietnameseToEnglish(
        [FromBody] VietnameseToEnglishRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Text))
            return BadRequest(ApiResponse.Fail<object>("Text is required."));
        var translated = await _translationService.VietnameseToEnglishAsync(request.Text, cancellationToken);
        return Ok(ApiResponse.Ok(new VietnameseToEnglishResponse(request.Text, translated)));
    }
}

public sealed record VietnameseToEnglishRequest(string Text);
public sealed record VietnameseToEnglishResponse(string SourceText, string TranslatedText);
