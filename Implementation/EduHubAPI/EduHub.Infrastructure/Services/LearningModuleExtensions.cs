using EduHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Infrastructure.Services;

public static class LearningModuleExtensions
{
    public static IServiceCollection AddLearningModule(this IServiceCollection services)
    {
        services.AddScoped<ILearningService, LearningService>();
        services.AddScoped<IQuizService, QuizService>();
        services.AddScoped<ICertificateService, CertificateService>();
        return services;
    }
}
