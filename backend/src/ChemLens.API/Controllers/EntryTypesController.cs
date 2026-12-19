using System.Text.Json;
using ChemLens.BLL.Dtos;
using ChemLens.BLL.Services;
using ChemLens.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChemLens.API.Controllers;

[ApiController]
[Route("api/entry-types")]
[Authorize(Policy = Permissions.ContentWrite)]
public sealed class EntryTypesController : ControllerBase
{
    private readonly EntryTypeDefinitionService _service;

    public EntryTypesController(EntryTypeDefinitionService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = true, CancellationToken cancellationToken = default)
    {
        var items = await _service.GetAsync(includeInactive, cancellationToken);
        return Ok(ApiResponse.Ok(items));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EntryTypeDefinitionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var item = await _service.CreateAsync(request, cancellationToken);
            return Ok(ApiResponse.Ok(item));
        }
        catch (Exception exception) when (exception is ArgumentException or JsonException)
        {
            return BadRequest(ApiResponse.Fail<object>(exception.Message));
        }
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] EntryTypeDefinitionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var item = await _service.UpdateAsync(id, request, cancellationToken);
            return item is null
                ? NotFound(ApiResponse.Fail<object>("Entry type not found."))
                : Ok(ApiResponse.Ok(item));
        }
        catch (Exception exception) when (exception is ArgumentException or JsonException)
        {
            return BadRequest(ApiResponse.Fail<object>(exception.Message));
        }
    }

    [Authorize(Policy = Permissions.ContentDelete)]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var deleted = await _service.DeleteAsync(id, cancellationToken);
        return deleted ? Ok(ApiResponse.Ok(new { id, deleted = true })) : NotFound(ApiResponse.Fail<object>("Entry type not found."));
    }
}
