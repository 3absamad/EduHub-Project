using EduHub.Application.Abstractions;
using EduHub.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.Infrastructure.Services;

/// <summary>Dependency injection registrations for Enrollment, Coupon, and Stripe Payment services.</summary>
public static class EnrollmentModuleExtensions
{
    /// <summary>Registers enrollment access, enrollment, coupon, and payment services.</summary>
    public static IServiceCollection AddEnrollmentModule(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<StripeOptions>(config.GetSection(StripeOptions.SectionName));
        services.AddScoped<IEnrollmentAccess, EnrollmentAccess>();
        services.AddScoped<IStripeGateway, StripeGateway>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();
        services.AddScoped<ICouponService, CouponService>();
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }
}
