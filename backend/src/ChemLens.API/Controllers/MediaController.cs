using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/media")]
public sealed class MediaController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public MediaController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [Authorize(Policy = Permissions.ContentWrite)]
    [HttpPost("upload")]
    [RequestSizeLimit(50_000_000)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest(ApiResponse.Fail<object>("A file is required."));

        var allowed = file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase) ||
                      file.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);
        if (!allowed)
            return BadRequest(ApiResponse.Fail<object>("Only image and video files are allowed."));
        if (file.Length > 50_000_000)
            return BadRequest(ApiResponse.Fail<object>("Files must be 50 MB or smaller."));

        var extension = Path.GetExtension(file.FileName);
        if (extension.Length > 10)
            return BadRequest(ApiResponse.Fail<object>("Invalid file extension."));
        var safeName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var mediaRoot = Path.Combine(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"), "media");
        Directory.CreateDirectory(mediaRoot);
        await using var stream = System.IO.File.Create(Path.Combine(mediaRoot, safeName));
        await file.CopyToAsync(stream, cancellationToken);

        var url = $"{Request.Scheme}://{Request.Host}/media/{safeName}";
        return Ok(ApiResponse.Ok(new MediaUploadResponse(url, safeName, file.ContentType, file.Length)));
    }
}

public sealed record MediaUploadResponse(string Url, string FileName, string ContentType, long Size);
