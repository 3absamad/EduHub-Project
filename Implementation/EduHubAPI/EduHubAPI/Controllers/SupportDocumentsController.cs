using EduHub.Application.Dtos.AiDtos;
using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Manages administrator support documents used by AI support features.</summary>
/// <param name="docs">The support document service.</param>
[ApiController]
[Route("api/admin/support-documents")]
[Authorize(Roles = "Admin")]
public class SupportDocumentsController(ISupportDocumentService docs) : ControllerBase
{
    /// <summary>Lists all support documents.</summary>
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await docs.ListAsync(ct));

    /// <summary>Creates a support document.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SupportDocumentRequest request, CancellationToken ct)
    { 
        var r = await docs.CreateAsync(request, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    /// <summary>Updates a support document.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SupportDocumentRequest request, CancellationToken ct)
    { 
        var r = await docs.UpdateAsync(id, request, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    /// <summary>Deletes a support document.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    { 
        var r = await docs.DeleteAsync(id, ct); 
        return r.IsSuccess ? NoContent() : r.ToProblem(); 
    }
}
