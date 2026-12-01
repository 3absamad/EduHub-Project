
using EduHub.Application.Abstractions;
using EduHub.Application.Common.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers
{
    /// <summary>
    /// Provides API endpoints for creating, updating, deleting, retrieving, and submitting quizzes.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;

        /// <summary>
        /// Initializes a new instance of the QuizzesController.
        /// </summary>
        public QuizzesController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        /// <summary>
        /// Creates a quiz for a lesson.
        /// </summary>
        [HttpPost("lesson/{lessonId}")]
        public async Task<IActionResult> CreateQuiz(
            int lessonId,
            [FromBody] CreateQuizDto dto,
            CancellationToken ct)
        {
            try
            {
                var quizId = await _quizService.CreateQuizAsync(
                    lessonId, dto, ct);

                return Ok(new { Id = quizId });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { Message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Updates an existing quiz.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuiz(
            int id,
            [FromBody] CreateQuizDto dto,
            CancellationToken ct)
        {
            try
            {
                await _quizService.UpdateQuizAsync(id, dto, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { Message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Deletes an existing quiz.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuiz(
            int id,
            CancellationToken ct)
        {
            try
            {
                await _quizService.DeleteQuizAsync(id, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves a quiz for a student without exposing correct answers.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuiz(
            int id,
            CancellationToken ct)
        {
            try
            {
                var quiz = await _quizService.GetQuizAsync(id, ct);
                return Ok(quiz);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Submits a student's answers and returns the quiz result.
        /// </summary>
        [HttpPost("{id}/submit")]
        public async Task<IActionResult> SubmitQuiz(
            int id,
            [FromBody] SubmitQuizDto dto,
            CancellationToken ct)
        {
            try
            {
                var result = await _quizService.SubmitAsync(id, dto, ct);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
