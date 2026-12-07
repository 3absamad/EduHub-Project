using EduHub.Application.Common;
using EduHub.Application.Dtos.CouponDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Endpoints for coupon validation and administration.</summary>
[ApiController]
[Route("api/coupons")]
[Authorize]
public sealed class CouponsController(ICouponService couponService) : ControllerBase
{
    /// <summary>Validates a coupon code for a specific course and returns the discounted price.</summary>
    /// <param name="request">Coupon code and course ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Validation result and price breakdown.</returns>
    /// <response code="200">Returns validation result.</response>
    /// <response code="400">Invalid request payload.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">Course not found.</response>
    [HttpPost("validate")]
    [Authorize(Roles = Roles.Student)]
    [ProducesResponseType(typeof(CouponValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Validate([FromBody] ValidateCouponRequest request, CancellationToken ct)
    {
        var result = await couponService.ValidateAsync(request, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Gets a paginated list of all coupons.</summary>
    /// <param name="page">1-based page number.</param>
    /// <param name="pageSize">Page size (1 to 50).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paged list of coupons.</returns>
    /// <response code="200">Returns paged coupons.</response>
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(PagedList<CouponResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 12, CancellationToken ct = default)
    {
        var result = await couponService.GetAllAsync(page, pageSize, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Creates a new discount coupon.</summary>
    /// <param name="request">Coupon creation payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created coupon.</returns>
    /// <response code="201">Coupon created.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="409">Duplicate coupon code.</response>
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(CouponResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateCouponRequest request, CancellationToken ct)
    {
        var result = await couponService.CreateAsync(request, ct);
        return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
    }

    /// <summary>Updates an existing coupon.</summary>
    /// <param name="id">Coupon identifier.</param>
    /// <param name="request">Updated coupon fields.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The updated coupon.</returns>
    /// <response code="200">Coupon updated.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="404">Coupon not found.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(CouponResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCouponRequest request, CancellationToken ct)
    {
        var result = await couponService.UpdateAsync(id, request, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Soft-deletes a coupon by marking it inactive.</summary>
    /// <param name="id">Coupon identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Coupon deactivated.</response>
    /// <response code="404">Coupon not found.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await couponService.DeleteAsync(id, ct);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
