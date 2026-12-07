using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.UserManagment;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services.P2;

/// <summary>
/// Manages the signed-in user's profile and password using ASP.NET Identity.
/// </summary>
public sealed class ProfileService(UserManager<User> userManager, ICurrentUserService currentUser, IUnitOfWork unitOfWork) : IProfileService
{
    /// <summary>
    /// Gets the current user's profile.
    /// </summary>
    public async Task<Result<ProfileResponse>> GetAsync(CancellationToken ct = default)
    {
        if(currentUser.UserId is not int id) return Result<ProfileResponse>.Fail(Errors.Unauthorized);
        var user=await userManager.Users.Include(u=>u.StudentProfile).Include(u=>u.InstructorProfile).FirstOrDefaultAsync(u=>u.Id==id,ct);
        return user is null?Result<ProfileResponse>.Fail(ErrorType.NotFound,"User not found."):Result<ProfileResponse>.Success(Map(user));
    }

    /// <summary>
    /// Updates editable profile fields without changing the user's email or role.
    /// </summary>
    public async Task<Result<ProfileResponse>> UpdateAsync(UpdateProfileRequest request, CancellationToken ct = default)
    {
        if(currentUser.UserId is not int id) return Result<ProfileResponse>.Fail(Errors.Unauthorized);
        if(string.IsNullOrWhiteSpace(request.FirstName)||string.IsNullOrWhiteSpace(request.LastName)||request.FirstName.Length>100||request.LastName.Length>100)
            return Result<ProfileResponse>.Fail(ErrorType.Validation,"First and last name are required and must be at most 100 characters.");
        var user=await userManager.Users.Include(u=>u.StudentProfile).Include(u=>u.InstructorProfile).FirstOrDefaultAsync(u=>u.Id==id,ct);
        if(user is null)return Result<ProfileResponse>.Fail(ErrorType.NotFound,"User not found.");
        user.FirstName=request.FirstName.Trim();user.LastName=request.LastName.Trim();user.Bio=request.Bio?.Trim();user.ProfilePictureUrl=request.ProfilePictureUrl?.Trim();user.UpdatedAt=DateTime.UtcNow;
        if(user.StudentProfile is not null && request.EducationLevel is not null) user.StudentProfile.EducationLevel=request.EducationLevel.Trim();
        if(user.InstructorProfile is not null && request.Qualifications is not null) user.InstructorProfile.Qualifications=request.Qualifications.Trim();
        var result=await userManager.UpdateAsync(user);
        if(!result.Succeeded)return Result<ProfileResponse>.Fail(ErrorType.Validation,string.Join("; ",result.Errors.Select(e=>e.Description)));
        return Result<ProfileResponse>.Success(Map(user));
    }

    /// <summary>
    /// Changes the current user's password and revokes their active refresh tokens.
    /// </summary>
    public async Task<Result> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        if(currentUser.UserId is not int id)return Result.Fail(Errors.Unauthorized);
        if(string.IsNullOrWhiteSpace(request.NewPassword)||request.NewPassword.Length<8)return Result.Fail(ErrorType.Validation,"New password must contain at least 8 characters.");
        var user=await userManager.FindByIdAsync(id.ToString());
        if(user is null)return Result.Fail(ErrorType.NotFound,"User not found.");
        var result=await userManager.ChangePasswordAsync(user,request.CurrentPassword,request.NewPassword);
        if(!result.Succeeded)return Result.Fail(ErrorType.Validation,string.Join("; ",result.Errors.Select(e=>e.Description)));
        var tokens=unitOfWork.Repository<RefreshToken>().Query().Where(t=>t.UserId==id && t.RevokedAt==null).ToList();
        foreach(var token in tokens){var tracked=await unitOfWork.Repository<RefreshToken>().GetByIdAsync(token.Id,ct);if(tracked is not null){tracked.RevokedAt=DateTime.UtcNow;unitOfWork.Repository<RefreshToken>().Update(tracked);}}
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private static ProfileResponse Map(User user)=>new(user.Id,user.Email??string.Empty,user.FirstName,user.LastName,user.Bio,user.ProfilePictureUrl,user.StudentProfile?.EducationLevel,user.InstructorProfile?.Qualifications);
}
