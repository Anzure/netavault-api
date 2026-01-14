using Microsoft.AspNetCore.Mvc;
using NetaVault.Api.Services;

namespace NetaVault.Api.Controllers;

[ApiController]
[Route("files")]
public sealed class FilesController : ControllerBase
{
    private readonly FileService _service;

    public FilesController(FileService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file.Length == 0)
            return BadRequest("Empty file");

        var id = await _service.UploadAsync(file);
        return Ok(new { id });
    }
}