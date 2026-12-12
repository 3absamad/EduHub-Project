using EduHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Infrastructure.Services;

/// <summary>Dependency injection registrations for Learning, Quiz, and Certificate services.</summary>
public static class LearningModuleExtensions
{
    /// <summary>Registers learning, quiz, and certificate services.</summary>
    public static IServiceCollection AddLearningModule(this IServiceCollection services)
    {
        services.AddScoped<ILearningService, LearningService>();
        services.AddScoped<IQuizService, QuizService>();
        services.AddScoped<ICertificateService, CertificateService>();
        return services;
    }
}
