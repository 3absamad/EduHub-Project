using EduHub.Application.Abstractions;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EduHub.Infrastructure.Services;

/// <summary>Dependency injection registrations for the Courses module and persistence repositories.</summary>
public static class CoursesModuleExtensions
{
    /// <summary>Registers repositories, unit of work, and Courses, Sections, Lessons, and Approval services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddCoursesModule(this IServiceCollection services)
    {
        services.TryAddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.TryAddScoped<IUnitOfWork, UnitOfWork>();
        services.TryAddScoped<INotificationService, NotificationService>();

        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<ISectionService, SectionService>();
        services.AddScoped<ILessonService, LessonService>();
        services.AddScoped<ICourseApprovalService, CourseApprovalService>();
        return services;
    }
}
