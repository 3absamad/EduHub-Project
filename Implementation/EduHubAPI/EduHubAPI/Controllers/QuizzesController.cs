using EduHub.Application.Dtos.QuizDtos;
using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

[ApiController]
[Route("api/quizzes")]
[Authorize]
public class QuizzesController(IQuizService quizService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Create(CreateQuizRequest request, CancellationToken ct) { var result = await quizService.CreateAsync(request, ct); return result.IsSuccess ? CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value) : result.ToProblem(); }
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Update(int id, UpdateQuizRequest request, CancellationToken ct) { var result = await quizService.UpdateAsync(id, request, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) { var result = await quizService.DeleteAsync(id, ct); return result.IsSuccess ? NoContent() : result.ToProblem(); }
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Get(int id, CancellationToken ct) { var result = await quizService.GetForStudentAsync(id, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
    [HttpPost("{id:int}/submit")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Submit(int id, SubmitQuizRequest request, CancellationToken ct) { var result = await quizService.SubmitAsync(id, request, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
}
