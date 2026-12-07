using EduHub.Application.Dtos.AiDtos;
using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

[ApiController]
[Route("api/admin/support-documents")]
[Authorize(Roles = "Admin")]
public class SupportDocumentsController(ISupportDocumentService docs) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await docs.ListAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SupportDocumentRequest request, CancellationToken ct)
    { 
        var r = await docs.CreateAsync(request, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SupportDocumentRequest request, CancellationToken ct)
    { 
        var r = await docs.UpdateAsync(id, request, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    { 
        var r = await docs.DeleteAsync(id, ct); 
        return r.IsSuccess ? NoContent() : r.ToProblem(); 
    }
}